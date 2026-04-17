using System;

namespace Sunexpert.FreshProduction.Domain.Customize
{
    public class PrfTurnCalibratedSupplyAllCE
    {
        public DateTime? RcfDateCalibrated { get; set; }
        public DateTime? DateBegin { get; set; }
        public string StartTime { get; set; }
        public TimeSpan? FinalHour { get; set; }
        public int? AmountJabasAbast { get; set; }
        public int? RemainingCrates { get; set; }
        public string VrtName { get; set; }
    }
}
