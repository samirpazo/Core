using System;
using System.Collections.Generic;

namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzChamberDispatchTunnelsChamber
    {
        public int CdtID { get; set; }
        public string CdtDescription { get; set; }
        public int CdtStatus { get; set; }
        public DateTime SecCreate { get; set; }
        public DateTime SecUpdate { get; set; }
        public int UsrID { get; set; }
        public int UsrUpdate { get; set; }
        public decimal CdtCapacityTon { get; set; }
        public int CdtCapacity { get; set; }
        public int CdtWarehouses { get; set; }
        public int CdtNumberSides { get; set; }
        public List<FrzChamberDispatchTunnelsDetails> tunnelsDetails { get; set; }
    }
}
