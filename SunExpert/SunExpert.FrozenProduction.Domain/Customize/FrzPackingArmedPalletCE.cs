using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzPackingArmedPalletCE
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
        public string CumNombre { get; set; }
        public string PloDescription { get; set; }
        public int? TypePacking { get; set; }
        public string DedDescription { get; set; }
        public DateTime? DateBegin { get; set; }
        public DateTime? DateEnd { get; set; }
        public List<FrzPackingArmedPalletDetailCE> palletDetails { get; set; }
        public decimal? WeightNetBoxes { get; set; }

        public int? PapIDt { get; set; }

        public int? UsrUpdateID { get; set; }
        public int? UsrCreateID { get; set; }
        public List<int> List { get; set; }
        public string PalletGroupIDDetail { get; set; }
        public int? PalletGroupID { get; set; }

        public int? PadID { get; set; }
        public int? isGroup { get; set; }

        public int? isRepacking { get; set; }
        public string HourBegin { get; set; }
        public int? TypeCultive { get; set; }
        public int? VrtID { get; set; }
        public int? AreID { get; set; }

        public string TypeCultiveName { get; set; }
        public string TypeCutName { get; set; }
        public string TypePresentationName { get; set; }
        public string VrtDescription { get; set; }
        public string CecDescription { get; set; }
        public string Observation { get; set; }
        public string CbdBrans { get; set; }
        public string TraceabilityIDs { get; set; }
        public string StateFinalName { get; set; }
        public int? CbdID { get; set; }
        public int? CmaID { get; set; }
    }
}
