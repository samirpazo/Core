using System;

namespace Sunexpert.FreshProduction.Domain.Customize
{
    public class PrfTurnReceptionFreshTruckCE
    {

        public DateTime? RftDate { get; set; }
        public int? RftID { get; set; }
        public string RftPlate { get; set; }
        public int? QTD { get; set; }
        public int? RftQuantityJabas { get; set; }
        public TimeSpan? RftDateBegin { get; set; }
        public TimeSpan? RftDateEnd { get; set; }
        public int? RftMinute { get; set; }
        public TimeSpan? RftHour { get; set; }
        public int? RftYear { get; set; }
        public int? RftWeek { get; set; }
        public string RftDay { get; set; }
        public int? RftIntervalHour { get; set; }
        public string RftGang { get; set; }
        public int? RftWorker { get; set; }
    }
}
