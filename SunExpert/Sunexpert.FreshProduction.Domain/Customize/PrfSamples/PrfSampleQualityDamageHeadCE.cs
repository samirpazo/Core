using System;

namespace Sunexpert.FreshProduction.Domain.Customize
{
    public class PrfSampleQualityDamageHeadCE
    {
        public int SqhID { get; set; }
        public int? SddID { get; set; }
        public int? SquID { get; set; }
        public byte? SecStatus { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public int? RcfID { get; set; }
        public decimal? TotalDamage { get; set; }
        public int? RcfGngID { get; set; }

        public decimal? FirstFruit { get; set; }
        public decimal? SecondFruit { get; set; }
        public decimal? BigFruit { get; set; }
        public decimal? SmallFruit { get; set; }
    }
}
