using System;

namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzChamberPrePackingDetail
    {
        public int CpdID { get; set; }
        public int CppID { get; set; }
        public int PadID { get; set; }
        public int PapID { get; set; }
        public decimal TotalBagWeight { get; set; }
        public int TotalBox { get; set; }
        public string TraceabilityID { get; set; }
        public int TypeCultive { get; set; }
        public int TypeCrop { get; set; }
        public int TypePacking { get; set; }
        public int TypeCut { get; set; }
        public virtual FrzChamberPrePacking PrePacking { get; set; }
        public DateTime SecCreate { get; set; }
        public DateTime SecUpdate { get; set; }
        public decimal TotalBagWeightAvailable { get; set; }
        public int TotalBoxAvailable { get; set; }
        public int VrtID { get; set; }
        public byte IsPicking { get; set; }
        public DateTime DueDate { get; set; }
        public int CidID { get; set; }
        public int SecStatus { get; set; }
        public int PPaletized { get; set; }
        public int TotalBoxP { get; set; }
        public int TypePrePacking { get; set; }
        public Boolean Exclusive { get; set; }
        public int CidIDPaletized { get; set; }
        public decimal TotalBagWeightP { get; set; }
    }
}
