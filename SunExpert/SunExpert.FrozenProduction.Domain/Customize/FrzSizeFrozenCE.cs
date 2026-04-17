using System;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzSizeFrozenCE
    {
        public int? SzfID { get; set; }
        public int? FfsID { get; set; }
        public int? VrtID { get; set; }
        public string VrtDescription { get; set; }
        public byte? TypeSize { get; set; }
        public string TypeSizeName { get; set; }
        public decimal? SzfValue { get; set; }
        public byte? SzfState { get; set; }
        public byte? SecStatus { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
        public int? UsrUpdateID { get; set; }
        public int? UsrCreateID { get; set; }
    }
}
