using System;

namespace Sunexpert.FreshProduction.Domain
{
    public class PrfSampleQualityDetail
    {
        public PrfSampleQualityDetail()
        {
            this.SecUpdate = DateTime.Now;
        }
        public int SqdID { get; set; }
        public int SquID { get; set; }
        public byte? TypeQuality { get; set; }
        public int? SqdValue { get; set; }
        public byte? SqdStatus { get; set; }
        public byte? SecStatus { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public virtual PrfSampleQuality PrfSampleQuality { get; set; }

    }
}
