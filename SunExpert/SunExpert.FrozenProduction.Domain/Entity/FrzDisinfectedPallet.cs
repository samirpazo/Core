using System;

namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzDisinfectedPallet
    {
        public int DspID { get; set; }
        public int? LlpID { get; set; }
        public int? PprID { get; set; }
        public int SplID { get; set; }
        public byte TypeDisinfectant { get; set; }
        public string DspOtherDisinfectant { get; set; }
        public decimal DspInitialConcentration { get; set; }
        public decimal DspRepowering { get; set; }
        public decimal DspFinalConcentration { get; set; }
        public decimal DspDiveTime { get; set; }
        public byte TypeCorrelativeAction { get; set; }
        public byte TypeWaterLevel { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int UsrUpdateID { get; set; }
        public DateTime SecUpdate { get; set; }

        public int TtmID { get; set; }
        public byte? DspOrigin { get; set; }

        public string DspObservation { get; set; }

        public int SlsID { get; set; }
        public DateTime? DspHour { get; set; }
    }
}
