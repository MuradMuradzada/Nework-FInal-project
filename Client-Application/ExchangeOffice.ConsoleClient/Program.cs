using System;
using System.ServiceModel;
using ExchangeOffice.Contracts.Models;
using ExchangeOffice.Contracts.Services;

namespace ExchangeOffice.ConsoleClient
{
    internal static class Program
    {
        private static void Main()
        {
            BasicHttpBinding binding = new BasicHttpBinding();
            EndpointAddress address = new EndpointAddress("http://localhost:5357/ExchangeOfficeService");
            ChannelFactory<IExchangeOfficeService> factory = new ChannelFactory<IExchangeOfficeService>(binding, address);
            IExchangeOfficeService client = factory.CreateChannel();
            IClientChannel channel = (IClientChannel)client;

            try
            {
                Console.WriteLine(client.Ping());

                ExchangeRateInfo usdRate = client.GetCurrentRate("USD");
                ExchangeRateInfo eurRate = client.GetCurrentRate("EUR");
                ExchangeResult usdToPln = client.ExchangeCurrency(new ExchangeRequest
                {
                    FromCurrencyCode = "USD",
                    ToCurrencyCode = "PLN",
                    Amount = 100m
                });

                ExchangeResult eurToUsd = client.ExchangeCurrency(new ExchangeRequest
                {
                    FromCurrencyCode = "EUR",
                    ToCurrencyCode = "USD",
                    Amount = 50m
                });

                PrintRate(usdRate);
                PrintRate(eurRate);
                PrintResult(usdToPln);
                PrintResult(eurToUsd);

                channel.Close();
                factory.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Client error: {0}", ex.Message);
                channel.Abort();
                factory.Abort();
            }
        }

        private static void PrintRate(ExchangeRateInfo rate)
        {
            Console.WriteLine(
                "Rate: 1 {0} = {1:F4} PLN ({2:yyyy-MM-dd})",
                rate.CurrencyCode,
                rate.RatePln,
                rate.EffectiveDate);
        }

        private static void PrintResult(ExchangeResult result)
        {
            Console.WriteLine(
                "Exchange: {0:F2} {1} -> {2:F4} {3} at rate {4:F6}",
                result.OriginalAmount,
                result.FromCurrencyCode,
                result.ConvertedAmount,
                result.ToCurrencyCode,
                result.AppliedRate);
            Console.WriteLine(result.Notes);
        }
    }
}
