using System.Collections.Generic;
using System.Runtime.Serialization;

namespace ExchangeOffice.ServiceHost.Models
{
    [DataContract]
    internal class NbpRateResponse
    {
        [DataMember(Name = "currency")]
        public string Currency { get; set; }

        [DataMember(Name = "code")]
        public string Code { get; set; }

        [DataMember(Name = "rates")]
        public List<NbpRateItem> Rates { get; set; }
    }

    [DataContract]
    internal class NbpRateItem
    {
        [DataMember(Name = "effectiveDate")]
        public string EffectiveDate { get; set; }

        [DataMember(Name = "mid")]
        public decimal Mid { get; set; }
    }
}

