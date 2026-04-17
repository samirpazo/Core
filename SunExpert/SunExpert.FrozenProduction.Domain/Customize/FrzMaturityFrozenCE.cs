using System;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzMaturityFrozenCE
    {
        public int? FmfID { get; set; }
        public int? FfsID { get; set; }
        public byte? TypeMaturity { get; set; }
        public string TypeMaturityName { get; set; }
        public string VrtDescription { get; set; }
        public decimal? FmfValue { get; set; }
        public byte? TypeCultive { get; set; }
        public int? VrtID { get; set; }
        public byte? FmfStatus { get; set; }
        public byte? SecStatus { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }

    }
}
