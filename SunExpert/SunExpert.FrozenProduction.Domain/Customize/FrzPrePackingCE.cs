using System;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzPrePackingCE
    {
        public int PpkID { get; set; }
        public int ExpID { get; set; }
        public DateTime PpkDate { get; set; }
        public string CustomerID { get; set; }
        public int PpkQuantityBox { get; set; }
        public decimal PpkWeight { get; set; }
        public byte TypeCrop { get; set; }
        public byte TypeCultive { get; set; }
        public int VrtID { get; set; }
        public byte TypeBoxPresentation { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
    }
}
