using System;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzChamberPrePackingDispatchDetailCE
    {
        public int PpdID { get; set; }
        public int? PppID { get; set; }
        public decimal? TotalBagWeight { get; set; }
        public int? TotalBox { get; set; }
        public string TraceabilityID { get; set; }
        public int? TypeCultive { get; set; }
        public int? TypeCrop { get; set; }
        public int? TypePacking { get; set; }
        public int? SecStatus { get; set; }
        public DateTime? SecCreate { get; set; }
        public string DueDateString { get; set; }
        public DateTime? DueDate { get; set; }
        public string TypeCultiveName { get; set; }
        public string VrtName { get; set; }
        public string DescriptionProduct { get; set; }
    }
}
