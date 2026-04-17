using System;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzPhFrozenCE
    {
        public int? FpfID { get; set; }
        public int? FfsID { get; set; } // llave foranea 
        public string FpfPhValue { get; set; }
        public int? VrtID { get; set; }
        public string VrtDescription { get; set; }
        public byte? FpfStatus { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
    }
}
