using System;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzAssingBingToLineOutProcessCE
    {
        public int AbpID { get; set; }
        public int? PlpId { get; set; }
        public int? AbbID { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }

        public int? SecStatus { get; set; }
        public string PloDescription { get; set; }

        public DateTime? DateBegin { get; set; }
        public DateTime? DateEnd { get; set; }

        public string CumNombre { get; set; }
        public int? NumberOfBags { get; set; }
        public decimal? WeightNet { get; set; }
        public int? PklByp { get; set; }
    }
}
