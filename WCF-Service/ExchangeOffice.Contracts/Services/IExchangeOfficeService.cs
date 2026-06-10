using System.ServiceModel;
using ExchangeOffice.Contracts.Models;

namespace ExchangeOffice.Contracts.Services
{
    [ServiceContract]
    public interface IExchangeOfficeService
    {
        [OperationContract]
        string Ping();

        [OperationContract]
        ExchangeRateInfo GetCurrentRate(string currencyCode);

        [OperationContract]
        ExchangeResult ExchangeCurrency(ExchangeRequest request);
    }
}

