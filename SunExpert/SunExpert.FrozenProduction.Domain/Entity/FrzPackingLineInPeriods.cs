using System;

namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzPackingLineInPeriods
    {
        public int PipID { get; set; }
        public int CecID { get; set; }
        public int PklID { get; set; }
        public int PliID { get; set; }
        public int CumID { get; set; }
        public int TypeCut { get; set; }
        public DateTime DateBegin { get; set; }
        public DateTime DateEnd { get; set; }
        public DateTime SecCreate { get; set; }
        public DateTime SecUpdate { get; set; }
        public int UsrCreate { get; set; }
        public int UsrUpdate { get; set; }
        public int SecStatus { get; set; }
        public int PipStatus { get; set; }
        public int TypePeriod { get; set; }
        public int TypePacking { get; set; }
        public int TypeCultive { get; set; }
        public int TypeCrop { get; set; }
        public int TypeProduction { get; set; }
        public int TypeVariant { get; set; }
        public int StateFinal { get; set; }
        public int PchID { get; set; }
        public int TcpID { get; set; }
        public int CbdID { get; set; }
        public byte SendDiscard { get; set; }
    }
}
