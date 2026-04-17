using System;

namespace Sunexpert.FreshProduction.Domain.Entity
{
    public class PrfSampleQualityDamageDetail
    {
        public int SqdID { get; set; }
        public int SqhID { get; set; }
        public int SddID { get; set; }
        public decimal? SddValue { get; set; }
        public int SdpID { get; set; }
        public byte? TypeIntensity { get; set; }
        public byte? SddStatus { get; set; }

        public byte? SecStatus { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public int? RcfID { get; set; }

        //public virtual PrfSampleQualityDamage PrfSampleQualityDamage { get; set; }

    }
}
