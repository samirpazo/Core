using System;

namespace SunExpert.TechnicalAssistance.Domain
{
    public class TasProducer
    {
        public int PrdID { get; set; }
        public int PrsID { get; set; }          // FK DE PERSONA
        //public int? FagID { get; set; }          
        public string PrdCardCode { get; set; } //NUMERO DE CARNÉ DEL PRODUCTOR
        public string PrdCardName { get; set; }  // NOMBRE DEL PRODUCTOR
        public byte TypeProducer { get; set; }  // TIPO DE PRODUCTOR
        public byte TypeSupplier { get; set; }  // TIPO DE PROVEEDOR

        //public string PrdNumberCertificate { get; set; }
        //public string PrdCode { get; set; }
        public byte PrdStatus { get; set; }
        public byte SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public int? PrdStatusSap { get; set; }
        public DateTime SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
    }
}
