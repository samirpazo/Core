using System;
using System.Collections.Generic;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzChamberPalletLossesCE
    {
        public int PacID { get; set; }
        public int? PapID { get; set; }
        public int? PalletGroupID { get; set; }
        public string TraceabilityID { get; set; }
        public string HourBegin { get; set; }
        public int? TypePacking { get; set; }
        public int? NumberBoxes { get; set; }
        public decimal? WeightNetBoxes { get; set; }
        public byte? TypeCultive { get; set; }
        public byte? TypeCrop { get; set; }
        public int? NumberBoxesLosses { get; set; }
        public decimal? WeightNetBoxesLosses { get; set; }
        public string Observations { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
        public string TypePackingName { get; set; }
        public string TypeCultiveName { get; set; }
        public string TypeCropName { get; set; }
        public string TypeArmedName { get; set; }
        public List<FrzChamberPalletLossesDetailCE> palletDetails { get; set; }



        public DateTime? DateBegin { get; set; }
        public DateTime? DateEnd { get; set; }
        public int? CplID { get; set; }
        public int? NumberBoxesOriginal { get; set; }
        public decimal? WeightNetBoxesOriginal { get; set; }

        public int? CipID { get; set; }
        public int? CidID { get; set; }
        public string CumNombre { get; set; }
        public string DateIncome { get; set; }
        public string VrtDescription { get; set; }
        public string TypeCutName { get; set; }
        public string PalletLocation { get; set; }
        public string IsObservedName { get; set; }
        public string CecDescription { get; set; }
        public string CbdBrans { get; set; }
        public string RcfIDs { get; set; }
        public int? CumID { get; set; }
        public int? TypeCut { get; set; }
    }
}
