using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzPackingArmedPallet
    {
        [Key]
        public int PapID { get; set; }
        public int? CumID { get; set; }
        public int? PlpID { get; set; }
        public int? NumberBoxes { get; set; }
        public int? SecStatus { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
        public int? UsrUpdate { get; set; }
        public int? TypePacking { get; set; }
        public decimal? WeightNetBoxes { get; set; }

        public List<FrzPackingArmedPalletDetail> palletDetails { get; set; }

        public int isRepacking { get; set; }
        public int TypeCultive { get; set; }
        public int VrtID { get; set; }
        public string PalletGroupIDDetail { get; set; }
        public int TypeCut { get; set; }
        public int CbdID { get; set; }
        public int CmaID { get; set; }
        public string Observation { get; set; }

    }
}
