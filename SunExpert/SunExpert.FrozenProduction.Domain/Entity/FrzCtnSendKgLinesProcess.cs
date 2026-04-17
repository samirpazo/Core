using System;

namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzCtnSendKgLinesProcess
    {
        //public int KgmID { set; get; }
        public int LpcID { set; get; }
        public int ClpID { set; get; }
        public int ClpIDNew { set; get; }
        public int UsrID { set; get; }
        public int UsrUpdate { set; get; }
        public DateTime SecCreate { set; get; }
        public DateTime SecUpdate { set; get; }
        //public int TypeCultive { set; get; }
        public decimal AverageWeightJabaN { set; get; }
        //public int KgmStatus { set; get; }
        public byte SecStatus { set; get; }

        public int PchID { set; get; }
        public int RcfID { set; get; }
    }
}
