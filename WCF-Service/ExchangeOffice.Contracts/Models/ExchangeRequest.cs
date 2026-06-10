using System.Runtime.Serialization;

namespace ExchangeOffice.Contracts.Models
{
    [DataContract]
    public class ExchangeRequest
    {
        [DataMember(Order = 1)]
        public string FromCurrencyCode { get; set; }

        [DataMember(Order = 2)]
        public string ToCurrencyCode { get; set; }

        [DataMember(Order = 3)]
        public decimal Amount { get; set; }
    }
}

