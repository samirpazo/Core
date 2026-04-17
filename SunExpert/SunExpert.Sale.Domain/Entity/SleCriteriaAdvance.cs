using System;

namespace SunExpert.Sale.Domain
{
    public class SleCriteriaAdvance
    {
        public int CraID { get; set; }
        public string Code { get; set; }
        public string CraUnit { get; set; }
        public decimal? CraQuantity { get; set; }
        public byte? CraStatus { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
    }
}
