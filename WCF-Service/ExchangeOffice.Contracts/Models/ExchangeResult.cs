using System;
using System.Runtime.Serialization;

namespace ExchangeOffice.Contracts.Models
{
    [DataContract]
    public class ExchangeResult
    {
        [DataMember(Order = 1)]
        public string FromCurrencyCode { get; set; }

        [DataMember(Order = 2)]
        public string ToCurrencyCode { get; set; }

        [DataMember(Order = 3)]
        public decimal OriginalAmount { get; set; }

        [DataMember(Order = 4)]
        public decimal ConvertedAmount { get; set; }

        [DataMember(Order = 5)]
        public decimal AppliedRate { get; set; }

        [DataMember(Order = 6)]
        public DateTime EffectiveDate { get; set; }

        [DataMember(Order = 7)]
        public string Notes { get; set; }
    }
}

