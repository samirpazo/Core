using System;

namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzChamberPrePackingDispatchDetail
    {
        public int PpdID { get; set; }
        public int PppID { get; set; }
        public decimal TotalBagWeight { get; set; }
        public int TotalBox { get; set; }
        public string TraceabilityID { get; set; }
        public int TypeCultive { get; set; }
        public int TypeCrop { get; set; }
        public int TypePacking { get; set; }
        public int SecStatus { get; set; }
        public DateTime SecCreate { get; set; }
    }
}
