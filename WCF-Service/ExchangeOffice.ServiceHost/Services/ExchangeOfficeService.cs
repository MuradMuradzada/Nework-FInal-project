using System;
using System.Globalization;
using System.ServiceModel;
using ExchangeOffice.Contracts.Models;
using ExchangeOffice.Contracts.Services;

namespace ExchangeOffice.ServiceHost.Services
{
    public class ExchangeOfficeService : IExchangeOfficeService
    {
        private readonly INbpApiClient _nbpApiClient;

        public ExchangeOfficeService()
            : this(new NbpApiClient())
        {
        }

        internal ExchangeOfficeService(INbpApiClient nbpApiClient)
        {
            _nbpApiClient = nbpApiClient;
        }

        public string Ping()
        {
            return "ExchangeOfficeService is running.";
        }

        public ExchangeRateInfo GetCurrentRate(string currencyCode)
        {
            try
            {
                return _nbpApiClient.GetCurrentRate(currencyCode);
            }
            catch (ArgumentException ex)
            {
                throw new FaultException(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                throw new FaultException(ex.Message);
            }
        }

        public ExchangeResult ExchangeCurrency(ExchangeRequest request)
        {
            try
            {
                ValidateRequest(request);

                ExchangeRateInfo sourceRate = _nbpApiClient.GetCurrentRate(request.FromCurrencyCode);
                ExchangeRateInfo targetRate = _nbpApiClient.GetCurrentRate(request.ToCurrencyCode);

                decimal appliedRate = sourceRate.RatePln / targetRate.RatePln;
                decimal convertedAmount = request.Amount * appliedRate;

                return new ExchangeResult
                {
                    FromCurrencyCode = sourceRate.CurrencyCode,
                    ToCurrencyCode = targetRate.CurrencyCode,
                    OriginalAmount = request.Amount,
                    ConvertedAmount = decimal.Round(convertedAmount, 4, MidpointRounding.AwayFromZero),
                    AppliedRate = decimal.Round(appliedRate, 6, MidpointRounding.AwayFromZero),
                    EffectiveDate = sourceRate.EffectiveDate >= targetRate.EffectiveDate ? sourceRate.EffectiveDate : targetRate.EffectiveDate,
                    Notes = string.Format(
                        CultureInfo.InvariantCulture,
                        "Converted using NBP mid rates. 1 {0} = {1} {2}.",
                        sourceRate.CurrencyCode,
                        decimal.Round(appliedRate, 6, MidpointRounding.AwayFromZero),
                        targetRate.CurrencyCode)
                };
            }
            catch (ArgumentException ex)
            {
                throw new FaultException(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                throw new FaultException(ex.Message);
            }
        }

        private static void ValidateRequest(ExchangeRequest request)
        {
            if (request == null)
            {
                throw new ArgumentException("Exchange request cannot be null.");
            }

            if (string.IsNullOrWhiteSpace(request.FromCurrencyCode))
            {
                throw new ArgumentException("Source currency code is required.");
            }

            if (string.IsNullOrWhiteSpace(request.ToCurrencyCode))
            {
                throw new ArgumentException("Target currency code is required.");
            }

            if (request.Amount <= 0m)
            {
                throw new ArgumentException("Amount must be greater than zero.");
            }
        }
    }
}
