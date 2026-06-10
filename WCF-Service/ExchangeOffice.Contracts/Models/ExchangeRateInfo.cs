using System;
using System.Runtime.Serialization;

namespace ExchangeOffice.Contracts.Models
{
    [DataContract]
    public class ExchangeRateInfo
    {
        [DataMember(Order = 1)]
        public string CurrencyCode { get; set; }

        [DataMember(Order = 2)]
        public string CurrencyName { get; set; }

        [DataMember(Order = 3)]
        public decimal RatePln { get; set; }

        [DataMember(Order = 4)]
        public DateTime EffectiveDate { get; set; }
    }
}

