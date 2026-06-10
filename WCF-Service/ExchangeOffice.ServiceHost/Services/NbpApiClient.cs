using System;
using System.Globalization;
using System.IO;
using System.Net;
using System.Runtime.Serialization.Json;
using ExchangeOffice.Contracts.Models;
using ExchangeOffice.ServiceHost.Models;

namespace ExchangeOffice.ServiceHost.Services
{
    internal class NbpApiClient : INbpApiClient
    {
        private const string NbpEndpointTemplate = "https://api.nbp.pl/api/exchangerates/rates/A/{0}/?format=json";

        public ExchangeRateInfo GetCurrentRate(string currencyCode)
        {
            if (string.IsNullOrWhiteSpace(currencyCode))
            {
                throw new ArgumentException("Currency code is required.");
            }

            string normalizedCode = currencyCode.Trim().ToUpperInvariant();
            if (normalizedCode == "PLN")
            {
                return new ExchangeRateInfo
                {
                    CurrencyCode = "PLN",
                    CurrencyName = "Polish zloty",
                    RatePln = 1m,
                    EffectiveDate = DateTime.Today
                };
            }

            ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;

            string endpoint = string.Format(CultureInfo.InvariantCulture, NbpEndpointTemplate, normalizedCode);
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(endpoint);
            request.Method = "GET";
            request.Accept = "application/json";
            request.UserAgent = "ExchangeOffice.ServiceHost/1.0";

            try
            {
                using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
                using (Stream responseStream = response.GetResponseStream())
                {
                    if (responseStream == null)
                    {
                        throw new InvalidOperationException("NBP API returned an empty response.");
                    }

                    DataContractJsonSerializer serializer = new DataContractJsonSerializer(typeof(NbpRateResponse));
                    NbpRateResponse rateResponse = (NbpRateResponse)serializer.ReadObject(responseStream);
                    if (rateResponse == null || rateResponse.Rates == null || rateResponse.Rates.Count == 0)
                    {
                        throw new InvalidOperationException("NBP API response did not contain a rate.");
                    }

                    NbpRateItem latestRate = rateResponse.Rates[0];
                    return new ExchangeRateInfo
                    {
                        CurrencyCode = rateResponse.Code,
                        CurrencyName = rateResponse.Currency,
                        RatePln = latestRate.Mid,
                        EffectiveDate = DateTime.Parse(latestRate.EffectiveDate, CultureInfo.InvariantCulture)
                    };
                }
            }
            catch (WebException ex)
            {
                HttpWebResponse errorResponse = ex.Response as HttpWebResponse;
                if (errorResponse != null && errorResponse.StatusCode == HttpStatusCode.NotFound)
                {
                    throw new InvalidOperationException(
                        string.Format(CultureInfo.InvariantCulture, "Currency code '{0}' is not supported by the NBP API.", normalizedCode),
                        ex);
                }

                throw new InvalidOperationException("Failed to retrieve data from the NBP API.", ex);
            }
        }
    }
}
