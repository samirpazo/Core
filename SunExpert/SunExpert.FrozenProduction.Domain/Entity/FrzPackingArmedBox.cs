using System;
using System.Collections.Generic;

namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzPackingArmedBox
    {
        public int PaxID { get; set; }
        public int TotalBox { get; set; }
        public Decimal TotalBagWeight { get; set; }
        public int TotalBags { get; set; }
        public int PlpID { get; set; }
        public int TypePacking { get; set; }
        public int SecStatus { get; set; }
        public int PaxStatus { get; set; }
        public DateTime SecCreate { get; set; }
        public int CumID { get; set; }
        public List<FrzPackingArmedBoxDetail> boxDetails { get; set; }
        public int isRepacking { get; set; }
        public int PliID { get; set; }
        public int PipID { get; set; }

    }
}
