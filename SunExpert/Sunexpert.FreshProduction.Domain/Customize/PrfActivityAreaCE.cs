using System;

namespace Sunexpert.FreshProduction.Domain
{
    public class PrfActivityAreaCE
    {
        public int AtaID { get; set; }
        public byte? TypeShip { get; set; }
        public string TypeShipName { get; set; }
        public string AtaDescription { get; set; }
        public string DedDescription { get; set; }
        public byte? DedValue { get; set; }
        public byte? TypeArea { get; set; }
        public byte? AtaStatus { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }

    }
}