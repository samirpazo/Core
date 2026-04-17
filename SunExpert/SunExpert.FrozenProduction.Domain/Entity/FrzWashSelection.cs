using System;

namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzWashSelection
    {
        public int WssID { get; set; }
        public int FltID { get; set; }
        //public int LcsID { get; set; }
        public int RcfID { get; set; }
        public int WssQuantityJabas { get; set; }
        public DateTime WssHour { get; set; }
        public byte TypeSamplingLocation { get; set; }
        public byte TypeDisinfectant { get; set; }
        public string WssDisinfectantDetergent { get; set; }
        public decimal WssRepowering { get; set; }
        public string WssConcentration { get; set; }
        public int WssDiveTime { get; set; }
        public byte TypeWaterLevel { get; set; }
        public byte TypeCorrelativeAction { get; set; }
        public string WssObservation { get; set; }
        public int PrsID { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }


    }
}
