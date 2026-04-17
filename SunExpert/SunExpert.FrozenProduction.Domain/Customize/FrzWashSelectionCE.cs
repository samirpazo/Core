using System;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzWashSelectionCE
    {
        public int WssID { get; set; }
        public int? FltID { get; set; }
        public int? LcsID { get; set; }
        public int? RcfID { get; set; }
        public string FltName { get; set; }
        public string WssHour { get; set; }
        public int? WssQuantityJabas { get; set; }
        public byte? TypeSamplingLocation { get; set; }
        public string SlsName { get; set; }
        public byte? TypeDisinfectant { get; set; }
        public string TypeDisinfectantName { get; set; }
        public string WssDisinfectantDetergent { get; set; }
        public decimal? WssRepowering { get; set; }
        public string WssConcentration { get; set; }
        public int? WssDiveTime { get; set; }
        public byte? TypeWaterLevel { get; set; }
        public string TypeWaterLevelName { get; set; }
        public byte? TypeCorrelativeAction { get; set; }
        public string TypeCorrelativeActionName { get; set; }
        public string WssObservation { get; set; }
        public int? PrsID { get; set; }
        public string PrsName { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }

        public byte? TypeCultive { get; set; }




        public DateTime? DateInitial { get; set; }


        //Report
        public string WssHourFormat { get; set; }
        public string TypeWaterLevelAbbreviation { get; set; }
        public string LotProduction { get; set; }
        public string DdsResponsible { get; set; }

        public string Yuliano { get; set; }
    }
}
