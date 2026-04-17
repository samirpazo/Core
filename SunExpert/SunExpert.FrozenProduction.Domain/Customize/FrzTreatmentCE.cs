using System;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzTreatmentCE
    {
        public int? TtmID { get; set; }
        public DateTime? StartDate { get; set; }
        public int? TtmTurn { get; set; }
        public string TypeTurnName { get; set; }
        public DateTime? StartTime { get; set; }
        public DateTime? TtmDate { get; set; }
        public byte? TypeDisinfectant { get; set; }
        public int SplID { get; set; }
        public string TypeDisinfectantName { get; set; }
        public string TtmOtherDisinfectant { get; set; }
        public decimal? TtmInitialConcentration { get; set; }
        public decimal? TtmRepowering { get; set; }
        public decimal? TtmFinalConcentration { get; set; }
        public decimal? TtmDiveTime { get; set; }
        public string TtmObsCorrelativeAction { get; set; }
        public string TypeWaterLevelName { get; set; }
        public byte TypeWaterLevel { get; set; }//jmr
        public byte? TtmState { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }

        public byte? TypeCorrelativeAction { get; set; }

        public decimal? TmtPulpTemperature { get; set; }
        public decimal? TmtHotWaterBoiler { get; set; }

        public decimal? HotWaterWensor1 { get; set; }
        public decimal? HotWaterWensor2 { get; set; }
        public decimal? HeatTreatment { get; set; }


    }
}
