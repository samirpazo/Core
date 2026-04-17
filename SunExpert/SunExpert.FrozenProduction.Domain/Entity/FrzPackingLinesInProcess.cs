using System;

namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzPackingLinesInProcess
    {
        public int PliID { set; get; }
        public int PklID { set; get; }
        public int PggID { set; get; }
        public int TrnID { set; get; }
        public DateTime SecCreate { set; get; }
        public DateTime SecUpdate { set; get; }
        public int UsrID { set; get; }
        public DateTime? DateBegin { set; get; }
        public DateTime DateEnd { set; get; }
        public int TypeCultive { set; get; }
        public int SecStatus { set; get; }

    }
}
