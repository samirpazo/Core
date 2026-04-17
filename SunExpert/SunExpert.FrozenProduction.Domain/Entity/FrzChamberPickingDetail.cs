using System;

namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzChamberPickingDetail
    {
        public int ChdID { get; set; }
        public int ChpID { get; set; }
        public int CppID { get; set; }
        public int PadID { get; set; }
        public string PalletLocation { get; set; }
        public int PapID { get; set; }

        public decimal TotalBagWeight { get; set; }
        public int TotalBox { get; set; }
        public string TraceabilityID { get; set; }
        public int TypeCultive { get; set; }

        public int VrtID { get; set; }
        public int SecStatus { get; set; }
        public DateTime SecCreate { get; set; }
        public int ChdStatus { get; set; }
        public FrzChamberPicking picking { get; set; }
        public int @CpdID { get; set; }
    }
}
