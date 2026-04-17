using System;

namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzDisinfectedSelection
    {
        public int DssID { get; set; }
        public int FltID { get; set; }
        public int LcsID { get; set; }
        public int RcfID { get; set; }
        public int DssQuantityJabas { get; set; }
        public DateTime DssHour { get; set; }
        public int SlsID { get; set; }
        public byte TypeDisinfectant { get; set; }
        public string DssDisinfectantDetergent { get; set; }
        public decimal DssRepowering { get; set; }
        public string DssConcentration { get; set; }
        public int DssDiveTime { get; set; }
        public byte TypeWaterLevel { get; set; }
        public byte TypeCorrelativeAction { get; set; }
        public string DssObservation { get; set; }
        public int PrsID { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }
        public byte? TypeSampleLocation { get; set; }
        public byte? TypeCultive { get; set; }
    }
}
