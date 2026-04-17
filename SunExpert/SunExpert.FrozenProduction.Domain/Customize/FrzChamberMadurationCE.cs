using System.Collections.Generic;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzChamberMadurationCE
    {
        public int CchID { get; set; }
        public string CchName { get; set; }
        public int? CchCapacity { get; set; }
        public decimal? inParihuelaUsage { get; set; }
        public int? inTunnelState { get; set; }
        public string inTunnelStateName { get; set; }
        public string inTunnelStateColor { get; set; }
        public int? inAvailable { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public decimal? CchTemperatureBegin { get; set; }
        public decimal? CchTemperatureEnd { get; set; }
        public decimal? CchEthyleneHour { get; set; }
        public int? CchDay { get; set; }
        public List<FrzTonsInDayCE> TonsInDay { get; set; }
        public int? MtsID { get; set; }


    }
}
