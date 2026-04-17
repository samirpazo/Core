using System;

namespace Sunexpert.FreshProduction.Domain.Entity
{
    public class PrfIncidenceLiquidation
    {
        public int InlID { get; set; }
        public byte? TypeInl { get; set; }
        public string InlDescription { get; set; }
        public DateTime? InlDate { get; set; }
        public int LovID { get; set; }
        public int SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }

    }
}
