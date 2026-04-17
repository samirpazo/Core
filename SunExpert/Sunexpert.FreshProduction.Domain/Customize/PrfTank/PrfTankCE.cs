using System;

namespace Sunexpert.FreshProduction.Domain
{
    public class PrfTankCE
    {
        public int? TnkID { get; set; }
        public int TypeTankID { get; set; }
        public string TypeTankName { get; set; }
        public byte? TypeLineProcess { get; set; }
        public int? TnkNumberTreatment { get; set; }
        public int? TnkPosition { get; set; }
        public DateTime? TnkHourEntry { get; set; }
        public DateTime? TnkHourExit { get; set; }
        public byte? TnkState { get; set; }
        public int? LlpQuantityJaba { get; set; }

        public decimal? TemperatureBegin { get; set; }
        public string TypeDestinyName { get; set; }
    }
}
