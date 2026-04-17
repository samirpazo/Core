using System;

namespace Sunexpert.FreshProduction.Domain.Entity
{
    public class PrfContainer
    {
        public int CntID { get; set; }
        public string CntDescription { get; set; }
        public byte? CntStatus { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
    }
}
