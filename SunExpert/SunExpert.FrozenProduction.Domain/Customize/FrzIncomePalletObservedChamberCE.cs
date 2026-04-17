using System;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzIncomePalletObservedChamberCE
    {
        public int? PocID { get; set; }
        public int? CipID { get; set; }
        public int? CdtID { get; set; }
        public int? PapID { get; set; }
        public int? CdlID { get; set; }
        public byte? PocStatus { get; set; }

        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }


        public DateTime? DateBegin { get; set; }
        public DateTime? DateEnd { get; set; }

        public string DateIncome { get; set; }
        public string HourIncome { get; set; }
        public string CdtDescription { get; set; }
        public string CumNombre { get; set; }
        public int? NumberBoxes { get; set; }
        public string TypePackingName { get; set; }
        public decimal? WeightNetBoxes { get; set; }
        public string Dscription { get; set; }
        public byte? CdlLevel { get; set; }
        public int? NumberSide { get; set; }
        public int? NumberColumn { get; set; }
        public int? Lane { get; set; }


        public int? PalletGroupID { get; set; }
        public int? TypeObservation { get; set; }
        public string PalletLocation { get; set; }
        public string TypeCultiveName { get; set; }
        public string TypeObservationName { get; set; }
        public string PocObservation { get; set; }
        public int? PalletGroupIDParent { get; set; }
        public string RcfIDs { get; set; }
        public string CecDescription { get; set; }
        public string CbdBrans { get; set; }
        public string VrtDescription { get; set; }
        public string TypeCutName { get; set; }
        public int? CidID { get; set; }
        public int? TypeGroup { get; set; }
        public int? TypeSubGroup { get; set; }
    }
}
