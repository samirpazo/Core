using System;

namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzPrePacking
    {
        public int PpkID { get; set; }
        public DateTime PpkDate { get; set; }
        public string CustomerID { get; set; }
        public byte TypeCrop { get; set; }
        public byte TypeCultive { get; set; }
        public byte VrtID { get; set; }
        public byte TypeBoxPresentation { get; set; }
        public int PpkNumberShipment { get; set; }
        public int PpkNumberVersion { get; set; }
        public string PpkReasonChange { get; set; }
        public string PpkObservation { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int UsrUpdateID { get; set; }
        public DateTime SecUpdate { get; set; }
    }
}
