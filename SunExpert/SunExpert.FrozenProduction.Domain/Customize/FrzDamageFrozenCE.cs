using System;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzDamageFrozenCE
    {
        public int FdfID { get; set; }
        public int FfsID { get; set; } // llave foranea 
        public int? DfcID { get; set; }
        public string DfcName { get; set; }
        public string FdfDamageValue { get; set; }
        public decimal? FdfPercentage { get; set; }
        public decimal FdfAmountFruit { get; set; }
        public int VrtID { get; set; } // variedad
        public string VrtDescription { get; set; }
        public byte FdfStatus { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
    }
}
