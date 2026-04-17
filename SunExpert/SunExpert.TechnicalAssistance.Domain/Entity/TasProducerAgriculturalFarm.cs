using System;

namespace SunExpert.TechnicalAssistance.Domain
{
    public class TasProducerAgriculturalFarm
    {
        //
        public int PafID { get; set; }
        public int PrdID { get; set; }
        public int FagID { get; set; }
        public byte? PafStatus { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
        //public virtual TasProducer TasProducer { get; set; }
        //public virtual TasAgriculturalFarm TasAgriculturalFarm { get; set; }
    }
}
