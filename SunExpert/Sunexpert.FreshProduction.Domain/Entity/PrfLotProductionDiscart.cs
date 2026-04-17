using System;
using System.ComponentModel.DataAnnotations;

namespace Sunexpert.FreshProduction.Domain.Entity
{
    public class PrfLotProductionDiscart
    {
        [Key]
        public int DisLprID { get; set; }
        public double? DisWeightExp { get; set; }
        public double? DisWeigthDiscart { get; set; }
        public int? SecStatus { get; set; }
        public double? DisNetWeight { get; set; }
        public int? RcfID { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
        // public virtual List<PrfDetailaDiscartLpr> DetailDiscart { get; set; }
    }
}
