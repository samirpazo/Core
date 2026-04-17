using System.Collections.Generic;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzEnvironmentMadurationCE
    {
        public int MamID { get; set; }
        public string MamName { get; set; }
        public int? MamCapacity { get; set; }
        public decimal? inParihuelaUsage { get; set; }
        public int? inEnvironmentState { get; set; }
        public string inEnvironmentStateName { get; set; }
        public string inEnvironmentStateColor { get; set; }
        public int? inAvailable { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }

        public int? MtsID { get; set; }
        public string MtsDescription { get; set; }


        public decimal? MamTemperatureBegin { get; set; }
        public decimal? MamTemperatureEnd { get; set; }
        public decimal? MamEthyleneHour { get; set; }
        public int? MamDay { get; set; }

        public List<FrzTonsInDayCE> TonsInDay { get; set; }
    }
}
