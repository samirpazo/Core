using System;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzDisinfectedPalletCE
    {
        public int DspID { get; set; }
        public int? LlpID { get; set; }
        public int? PprID { get; set; }
        public int? SlpID { get; set; }
        public string SplName { get; set; }
        public byte? TypeDisinfectant { get; set; }
        public string TypeDisinfectantName { get; set; }
        public string DspOtherDisinfectant { get; set; }
        public decimal? DspInitialConcentration { get; set; }
        public decimal? DspRepowering { get; set; }
        public decimal? DspFinalConcentration { get; set; }
        public decimal? DspDiveTime { get; set; }
        public byte? TypeCorrelativeAction { get; set; }
        public string TypeCorrelativeActionName { get; set; }
        public byte? TypeWaterLevel { get; set; }
        public string TypeWaterLevelName { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }


        //datos extras


        public Int64? PprPosition { get; set; } // muestra la posicion de cada registro
        public string LlpIDDetail { get; set; }
        public decimal? PprWeightNet { get; set; }
        public decimal? PprWeightJaba { get; set; }
        public decimal? PprWeightGross { get; set; }
        public int? PprQuantityJaba { get; set; }
        public string TypeCultiveName { get; set; }
        public string TypeCropName { get; set; }
        public string TypeFrozenCategoryName { get; set; }
        public string TypeSelectionFrozenName { get; set; }
        public string VrtName { get; set; }

        public byte? LlpBalancePartition { get; set; }
        public int? TtmID { get; set; }

        public byte? DspOrigin { get; set; }

        public string DspObservation { get; set; }

        public int? RcfID { get; set; }

        public int? SlsID { get; set; }
        public byte? TypeCultive { get; set; }
        public DateTime? DspHour { get; set; }

        //para filtro de obtener datos para reporte de pdf
        public DateTime? DateInitial { get; set; }
        public string PrfYuliano { get; set; }


        //Report
        public string DssHourFormat { get; set; }
        public string TypeWaterLevelAbbreviation { get; set; }
        public string LotProduction { get; set; }
        public string DdsResponsible { get; set; }
        public int? LlpQuantityJaba { get; set; }

    }
}
