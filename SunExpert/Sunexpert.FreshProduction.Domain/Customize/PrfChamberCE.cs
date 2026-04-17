using System;

namespace Sunexpert.FreshProduction.Domain.Customize
{
    public class PrfChamberCE
    {

        public int? ChaID { get; set; }
        public int? SitrapID { get; set; }
        public string ChaDescription { get; set; }
        public byte? TypeFreshProductionDestination { get; set; }
        public byte? TypeChamberTunnel { get; set; }
        public byte? TypeDestiny { get; set; }
        public string TypeChamberTunnelName { get; set; }
        public byte? ChaStatus { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
        public string TypeFreshProductionDestinationText { get; set; }
        public string ChaStatusText { get; set; }
        public int? ChaCountCamera { get; set; }
        public DateTime? CocDateInitialProcess { get; set; }
        public string CoeTempEnvironment { get; set; }
        public decimal? ChaWeigthNet { get; set; }
    }
}
