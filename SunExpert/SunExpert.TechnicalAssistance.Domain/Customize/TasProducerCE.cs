using System;

namespace SunExpert.TechnicalAssistance.Domain
{
    public class TasProducerCE
    {
        public int? PrdID { get; set; }
        //public int? FagID { get; set; }
        public int? PrsID { get; set; }
        public string PersonText { get; set; }
        public string DocumentNumber { get; set; }
        public string FullName { get; set; }
        public byte? TypePrice { get; set; }
        public string PrdCardCode { get; set; }
        public string PrdCardName { get; set; }
        public byte? TypeSupplier { get; set; }
        public byte? TypeProducer { get; set; }
        //public string PrdNumberCertificate { get; set; }
        //public string PrdCode { get; set; }
        public string TypeSupplierText { get; set; }
        public string TypeProducerText { get; set; }
        public string PrsDocumentNumber { get; set; }
        public string PrdAddress { get; set; }
        public byte? PrdStatusSap { get; set; }
        public byte? SecStatus { get; set; }
        public byte? PrdStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
        public string ZonDescription { get; set; }
        public string SzoDescription { get; set; }
    }
}
