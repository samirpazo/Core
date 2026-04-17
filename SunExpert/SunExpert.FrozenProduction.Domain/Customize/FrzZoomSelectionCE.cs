using System;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzZoomSelectionCE
    {
        public int FzsID { get; set; }
        public string FzsDescription { get; set; }
        public byte? FzsStatus { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
    }
}
