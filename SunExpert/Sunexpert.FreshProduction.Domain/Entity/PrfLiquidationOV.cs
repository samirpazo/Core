using System;

namespace Sunexpert.FreshProduction.Domain.Entity
{
    public class PrfLiquidationOV
    {
        public int LovID { get; set; }
        public byte? LovStatus { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
    }
}
