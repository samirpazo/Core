using System;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzColorFrozenCE
    {
        public int FcfID { get; set; }
        public int FfsID { get; set; } // llave foranea
        public int CbcID { get; set; }

        public string CbcName { get; set; }

        public decimal? FcfColorValue { get; set; }
        public string CbcColor { get; set; }
        public byte TypeCultive { get; set; }
        public int VrtID { get; set; } // variedad 
        public string VrtDescription { get; set; }
        public byte FcfStatus { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
    }
}
