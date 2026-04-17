using System;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzBrixFrozenCE
    {
        public int FbfID { get; set; }
        public int FfsID { get; set; } // llave foranea
        public decimal FfsBrixValue { get; set; }
        public byte FfsStatus { get; set; }
        public int VrtID { get; set; } // variedad 
        public string VrtDescription { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
    }
}
