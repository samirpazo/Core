using System;

namespace Sunexpert.FreshProduction.Domain
{
    public class PrfLotProdCalibratedSupplyPalletCE
    {

        public int? LcsID { get; set; }
        public int? RcfID { get; set; }
        public string RcfNumberHarvestGuide { get; set; } //Guia de Cosecha
        public int? WpbNumberPallet { get; set; }
        public byte? TypeCalibrator { get; set; }
        public string TypeCalibratorName { get; set; }
        public byte? TypeTub { get; set; }
        public string TypeTubName { get; set; }
        public int? LcsAmountSupply { get; set; }
        public byte? TypeCultive { get; set; }
        public string TypeCultiveName { get; set; }
        public byte? TypeCrop { get; set; }
        public string TypeCropName { get; set; }
        public int? VrtID { get; set; }
        public string VrtName { get; set; }
        public byte? LcsState { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
    }
}
