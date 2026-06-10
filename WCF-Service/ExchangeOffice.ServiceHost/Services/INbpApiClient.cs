using ExchangeOffice.Contracts.Models;

namespace ExchangeOffice.ServiceHost.Services
{
    internal interface INbpApiClient
    {
        ExchangeRateInfo GetCurrentRate(string currencyCode);
    }
}

