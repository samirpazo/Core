using System;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzMaturationAmbientCE
    {
        public int MamID { get; set; }
        public string MamName { get; set; }
        public int? MamCapacity { get; set; }
        public int? MtsID { get; set; }
        public int PalletInside { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
        public string MtsDescription { get; set; }
        //public DateTime? SecUpdate { get; set; }
    }
}
