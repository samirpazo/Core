using System;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzDisinfectedSelectionCE
    {
        public int DssID { get; set; }
        public int? FltID { get; set; }
        public int? LcsID { get; set; }
        public int? RcfID { get; set; }
        public string FltName { get; set; }
        public string DssHour { get; set; }
        public int? DssQuantityJabas { get; set; }
        public int? SlsID { get; set; }
        public string SlsName { get; set; }
        public byte? TypeDisinfectant { get; set; }
        public string TypeDisinfectantName { get; set; }
        public string DssDisinfectantDetergent { get; set; }
        public decimal? DssRepowering { get; set; }
        public string DssConcentration { get; set; }
        public int? DssDiveTime { get; set; }
        public byte? TypeWaterLevel { get; set; }
        public string TypeWaterLevelName { get; set; }
        public byte? TypeCorrelativeAction { get; set; }
        public string TypeCorrelativeActionName { get; set; }
        public string DssObservation { get; set; }
        public int? PrsID { get; set; }
        public string PrsName { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }

        public byte? TypeCultive { get; set; }

        public byte? TypeSampleLocation { get; set; }
        public string TypeSampleLocationName { get; set; }


        public DateTime? DateInitial { get; set; }


        //Report
        public string DssHourFormat { get; set; }
        public string TypeWaterLevelAbbreviation { get; set; }
        public string LotProduction { get; set; }
        public string DdsResponsible { get; set; }
        public string Yuliano { get; set; }       
        public string TypeCultiveName { get; set; }

    }
}
