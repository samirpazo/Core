using System;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzChamberPrePackingDetailCE
    {
        public int CpdID { get; set; }
        public int? CppID { get; set; }
        public int? PadID { get; set; }
        public int? PapID { get; set; }
        public decimal? TotalBagWeight { get; set; }
        public int? TotalBox { get; set; }
        public string TraceabilityID { get; set; }
        public int? TypeCultive { get; set; }
        public int? TypeCrop { get; set; }
        public int? TypePacking { get; set; }
        public decimal? TotalBagWeightAvailable { get; set; }
        public int? TotalBoxAvailable { get; set; }
        public string PalletLocation { get; set; }
        public byte? IsPicking { get; set; }
        public int? VrtID { get; set; }
        public string VrtName { get; set; }
        public string DueDateString { get; set; }
        public DateTime? DueDate { get; set; }
        public int? PalletGroupID { get; set; }
        public string TypeCultiveName { get; set; }
        public int? CpdIDadd { get; set; }
        public string DateIncome { get; set; }
        public string HourIncome { get; set; }
        public string CumNombre { get; set; }
        public string TypePackingName { get; set; }
        public int? CidID { get; set; }
        public int? SecStatus { get; set; }
        public string VrtDescription { get; set; }
        public string TypePresentationName { get; set; }
        public string TypeCutName { get; set; }
        public string CecDescription { get; set; }
        public DateTime? SecCreate { get; set; }
        public string RcfIDs { get; set; }
        public string CbdBrans { get; set; }
        public string StateFinalString { get; set; }
        public string CumName { get; set; }
        public byte? SendGroup { get; set; }
        public int? IsObserved { get; set; }
        public string ObservedString { get; set; }
        public int? TypeCut { get; set; }
    }
}
