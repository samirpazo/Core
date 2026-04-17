using System;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzCoolingChamberCE
    {
        public int CchID { get; set; }
        public string CchName { get; set; }
        public int? CchCapacity { get; set; }
        public int PalletInside { get; set; }
        public byte? CchStatus { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }


        public int? MtsID { get; set; }
        public string MtsDescription { get; set; }
        public int? inParihuelaUsage { get; set; }
        public int? inTunnelState { get; set; }
        public string inTunnelStateName { get; set; }
        public string inTunnelStateColor { get; set; }



    }
}
