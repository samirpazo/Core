using System;

namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzFirmnessFrozen
    {
        public int FffID { get; set; }
        public int FfsID { get; set; } // llave foranea 
        public string FffFirmnessValue { get; set; }
        public int VrtID { get; set; }
        public byte FffStatus { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }
        public DateTime SecCreate { get; set; }
        public DateTime SecUpdate { get; set; }

        public virtual FrzfrozenSampling FrzfrozenSampling { get; set; }
    }
}
