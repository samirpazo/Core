using System;
using Sunexpert.FreshProduction.Domain.Entity;

namespace Sunexpert.FreshProduction.Domain
{
    public class PrfSampleQualityDamage
    {
        //public PrfSampleQualityDamage()
        //{
        //    this.SecUpdate = DateTime.Now;
        //}
        public int SddID { get; set; }
        public decimal? SddValue { get; set; }
        //public int SquID { get; set; }
        //cultivo daños config
        public int SdpID { get; set; }
        public byte? TypeIntensity { get; set; }
        public byte? SddStatus { get; set; }

        public byte? SecStatus { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public int SqhID { get; set; }

        public virtual PrfSampleQualityDamageHead PrfSampleQualityDamageHead { get; set; }
        //public virtual PrfSampleQuality PrfSampleQuality { get; set; }
    }
}
