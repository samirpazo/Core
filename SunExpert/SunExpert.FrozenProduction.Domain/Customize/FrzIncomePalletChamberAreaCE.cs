using System;
using System.Collections.Generic;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzIncomePalletChamberAreaCE
    {
        public int? PacID { get; set; }
        public int? PapID { get; set; }
        public int? CumID { get; set; }
        public int? NumberBoxes { get; set; }
        public int? PlpID { get; set; }
        public int? TypePacking { get; set; }
        public decimal? WeightNetBoxes { get; set; }


        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }


        public DateTime? DateBegin { get; set; }
        public DateTime? DateEnd { get; set; }
        public string DateIncome { get; set; }
        public string HourIncome { get; set; }
        public string CumNombre { get; set; }

        public string DetailsTraceabilityID { get; set; }
        public int? PwpID { get; set; }
        public string TraceabilityID { get; set; }
        public List<FrzPackingArmedPalletDetailCE> PalletDetailCEs { get; set; }
        public int? PalletGroupID { get; set; }
        public int? CipID { get; set; }
        public string TypePresentationName { get; set; }
        public string VrtDescription { get; set; }
        public string TypeCutName { get; set; }
        public int? TypeEntry { get; set; }
        public string TypeEntryName { get; set; }
        public string RcfIDs { get; set; }
        public string CbdBrans { get; set; }
        public string CecDescription { get; set; }
        public string Observation { get; set; }
        public int? CbdID { get; set; }
        public string ListTypesCultive { get; set; }
        public string ListTypesCut { get; set; }
        public string ListTypesPacking { get; set; }
        public int? CmaID { get; set; }
        public string TypeVariantString { get; set; }
        public string TypeProductiontString { get; set; }
        public string StateFinalString { get; set; }
        public string ListCumID { get; set; }
        public string TypeCultiveName { get; set; }

    }
}
