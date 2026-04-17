using System;

namespace Sunexpert.FreshProduction.Domain
{
    public class PrfPackingStretcherCE
    {
        public int? Line { get; set; }
        public int? LlpID { get; set; }
        public int? LppID { get; set; }
        public byte? TypeCaliber { get; set; }
        public string TypeCaliberName { get; set; }
        public string NameFull { get; set; }
        public int? RcfID { get; set; }
        public string RcfCode { get; set; }
        public int? LppQuantityJaba { get; set; }
        public int? Quantity { get; set; }

        // ********************************************************//
        public byte? TypeCultive { get; set; }
        public string TypeCultiveName { get; set; }
        public byte? TypeCrop { get; set; }
        public string TypeCropName { get; set; }
        public int? VrtID { get; set; }
        public string VrtName { get; set; }
        public byte? TypeProcessingPlant { get; set; }
        public string TypeProcessingPlantName { get; set; }
        public byte? TypeBaler { get; set; }
        public string TypeBalerName { get; set; }
        public int? FagID { get; set; }
        public string FagName { get; set; }

        public int? xCount { get; set; }

        public byte? IsRework { get; set; }



        public string TcDescription { get; set; }
        public decimal LppWeightAverageLot { get; set; }
        public string TypeZonLocationName { get; set; }
        public decimal PldWeight { get; set; }
        //public byte TypeProcessingPlant { get; set; }

        public DateTime SpdDate { get; set; }
        public DateTime? DateEndCooling { get; set; }
        public string TypePriority { get; set; }
    }
}
