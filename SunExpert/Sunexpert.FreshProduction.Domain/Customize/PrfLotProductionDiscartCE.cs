using System;

namespace Sunexpert.FreshProduction.Domain.Customize
{
    public class PrfLotProductionDiscartCE
    {
        public int DisLprID { get; set; }
        public double? DisWeightExp { get; set; }
        public double? DisWeigthDiscart { get; set; }
        public byte? SecStatus { get; set; }
        public double? DisNetWeight { get; set; }
        public int? RcfID { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }

    }
}
