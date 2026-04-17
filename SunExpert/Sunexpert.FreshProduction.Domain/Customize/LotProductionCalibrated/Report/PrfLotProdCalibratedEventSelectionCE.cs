using System;

namespace Sunexpert.FreshProduction.Domain
{
    public class PrfLotProdCalibratedEventSelectionCE
    {
        public DateTime? RcfDateCalibrated { get; set; }
        public DateTime? RcsDateHarvestSchedule { get; set; }
        public int? RcfID { get; set; }
        public string VrtName { get; set; }
        public int? AmountJabasWeigh { get; set; }
        public DateTime? StoBeginDate { get; set; }
        public DateTime? StoEndDate { get; set; }
        public int? TimeStopMinute { get; set; }
        public string RstDescription { get; set; }
    }
}
