using System;

namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzAssingBingToLineOutProcess
    {
        public int AbpID { get; set; }
        public int PlpId { get; set; }
        public int AbbID { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public DateTime SecUpdate { get; set; }

        public int SecStatus { get; set; }
        public int PwpID { get; set; }
        public int TrnID { get; set; }
        public int NumberOfBags { get; set; }
        public int TypePacking { get; set; }
        public int typeArmed { get; set; }
        public decimal WeightNet { get; set; }
        public string TraceabilityID { get; set; }
        public int PliID { get; set; }
        public int TypeCultive { get; set; }
        public int TypeCrop { get; set; }
        public int PklByp { get; set; }
        public int VrtID { get; set; }
        public int CumID { get; set; }
        public int TypeCut { get; set; }
        public int CecID { get; set; }
        public int PchID { get; set; }
    }
}
