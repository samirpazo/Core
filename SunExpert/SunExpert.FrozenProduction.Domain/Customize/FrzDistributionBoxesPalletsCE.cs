using System;
using System.Collections.Generic;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzDistributionBoxesPalletsCE
    {
        public int DbpID { get; set; }
        public int? CipID { get; set; }
        public int? PapID { get; set; }
        public byte? DbpStatus { get; set; }


        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }


        public int? PalletGroupID { get; set; }
        public int? NumberBoxes { get; set; }
        public decimal? WeightNetBoxes { get; set; }
        public string TraceabilityID { get; set; }
        public List<int> List { get; set; }
        public int? CountOfDivide { get; set; }
        public int? CipIDOrigin { get; set; }
        public List<int> ListEndProcess { get; set; }





    }
}
