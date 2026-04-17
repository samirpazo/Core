using System;

namespace SunExpert.TechnicalAssistance.Domain
{
    public class TasProducerContract
    {
        public int PctID { get; set; }
        public int PrdID { get; set; }
        public int CmaId { get; set; }
        public Decimal? PctPrice { get; set; }
        public Decimal? PctVolume { get; set; }
        public string PctTermsOfPayment { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public byte TypeProducerContract { get; set; }
        public DateTime BeginDateContract { get; set; }
        public DateTime EndDateContract { get; set; }

    }
}
