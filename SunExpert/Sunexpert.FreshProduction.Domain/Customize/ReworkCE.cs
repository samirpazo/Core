using System;

namespace Sunexpert.FreshProduction.Domain.Customize
{
    public class ReworkCE
    {
        public int RcfID { get; set; }
        public string RcfCode { get; set; }
        public string PrdCardName { get; set; }
        public string FagName { get; set; }
        public string FltName { get; set; }
        public string TypeCultiveName { get; set; }
        public string VrtName { get; set; }
        public string TypeCropName { get; set; }
        public decimal? WbbNetWeight { get; set; }

        public int? VrtID { get; set; }

        public string FltCodSenasa { get; set; }

        public byte? TypeShip { get; set; }
        public byte? TypeCrop { get; set; }
        public byte? TypeProcessingPlant { get; set; }
        public byte? TypeCultive { get; set; }
        public decimal? LdhWeightAverageJaba { get; set; }
        public decimal? AmountJabasWeigh { get; set; }
        public int? AmountJabasWeighSupplyPaLDifference { get; set; }

        public string TypeZonLocationName { get; set; }

        public DateTime? DateBegin { get; set; }
        public DateTime? DateEnd { get; set; }


    }
}
