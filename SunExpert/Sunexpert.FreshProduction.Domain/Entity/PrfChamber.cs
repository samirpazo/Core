using System;

namespace Sunexpert.FreshProduction.Domain.Entity
{
    public class PrfChamber
    {

        public int ChaID { get; set; }
        public int SitrapID { get; set; }
        public string ChaDescription { get; set; }
        public byte TypeFreshProductionDestination { get; set; }
        public byte TypeChamberTunnel { get; set; }
        public byte ChaStatus { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int UsrUpdateID { get; set; }
        public DateTime SecUpdate { get; set; }

    }
}
