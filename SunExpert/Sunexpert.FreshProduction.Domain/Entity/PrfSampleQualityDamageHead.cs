using System;
using System.Collections.Generic;

namespace Sunexpert.FreshProduction.Domain.Entity
{
    public class PrfSampleQualityDamageHead
    {
        public int SqhID { get; set; }
        public int SquID { get; set; }
        public byte? SecStatus { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public int? RcfID { get; set; }
        public int? NtpID { get; set; }

        public decimal? FirstFruit { get; set; }
        public decimal? SecondFruit { get; set; }
        public decimal? BigFruit { get; set; }
        public decimal? SmallFruit { get; set; }

        public virtual List<PrfSampleQualityDamage> PrfSampleQualityDamage { get; set; }
    }
}
