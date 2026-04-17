using System;

namespace SunExpert.TechnicalAssistance.Domain
{
    public class TasProducerContractCE
    {
        public int PctID { get; set; }
        public int PrdID { get; set; }
        public int CmaId { get; set; }
        public Decimal? PctPrice { get; set; }
        public Decimal? PctVolume { get; set; }
        public string PctTermsOfPayment { get; set; }
        public string PrdCardName { get; set; }
        public string PrdCardCode { get; set; }
        public string CmaName { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
        public byte? TypeProducerContract { get; set; }
        public string TypeProducerContractName { get; set; }
        public DateTime? BeginDateContract { get; set; }
        public DateTime? EndDateContract { get; set; }
        public int? StatusContract { get; set; }
        public string StatusContractName { get; set; }


    }
}
