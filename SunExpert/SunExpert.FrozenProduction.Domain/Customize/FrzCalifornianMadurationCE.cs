using System.Collections.Generic;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzCalifornianMadurationCE
    {
        public int ClfID { get; set; }
        public string ClfName { get; set; }
        public int? ClfCapacity { get; set; }
        public decimal? inParihuelaUsage { get; set; }
        public int? inCalifornianState { get; set; }
        public string inCalifornianStateName { get; set; }
        public string inCalifornianStateColor { get; set; }
        public int? inAvailable { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }

        public int? MtsID { get; set; }
        public string MtsDescription { get; set; }


        public decimal? ClfTemperatureBegin { get; set; }
        public decimal? ClfTemperatureEnd { get; set; }
        public decimal? ClfEthyleneHour { get; set; }
        public int? ClfDay { get; set; }

        public List<FrzTonsInDayCE> TonsInDay { get; set; }
    }
}
