namespace Sunexpert.FreshProduction.Domain
{
    public class PrfLotProdCalibratedCE
    {

        public int RcfID { get; set; } //Id Lote de Produccion
        public string RcfCode { get; set; } //Id Lote de Produccion
        public int? FagID { get; set; }
        public string FagName { get; set; }
        public string FltName { get; set; }
        public string PrdCardName { get; set; }
        public byte? TypeCultive { get; set; }
        public string TypeCultiveName { get; set; }
        public byte? TypeCrop { get; set; }

        public string TypeCropName { get; set; }

        public string TypeCertificationName { get; set; }

        public int? AmountJabasWeigh { get; set; } //Cantidad Jabas de lote de recepcion
        public decimal? WeightPalletAll { get; set; } // CANTIDAD DE KILOS ARMADOS 
        public int? AmountJabasWeighSupply { get; set; } //Cantidad de jabas abastecidas calibrado
        public int? AmountJabasWeighDifference { get; set; } //Diferencia de jabas por abastecer (AmountJabasWeigh - AmountJabasWeighSupply)
        public int? AmountJabasWeighSupplyParihuela { get; set; } //Cantidad de jabas - (Parihuelas ya armadas)
        public int? AmountJabasWeighSupplyPaLDifference { get; set; } //Cantidad de jabas restantes  - (Parihuelas ya armadas) (AmountJabasWeigh - AmountJabasWeighSupplyParihuela)
        public decimal? WbbGrossWeight { get; set; }
        public decimal? WbbNetWeight { get; set; }
        public int? VrtID { get; set; }
        public string VrtName { get; set; }
        public string TypeAlertName { get; set; }
        public string TypeAlertColor { get; set; }
        public string FltCodSenasa { get; set; }
        public byte? SecStatus { get; set; }
        public decimal? WeightSupplyCalibrated { get; set; } //Cantidad de KG CALIBRADOS
        public decimal? WeightSupplyCalibratedAll { get; set; }
        public int? AmountJabasSupplyI { get; set; }

        public string TypeZonLocationName { get; set; }

        public decimal? AverageWeightJaba { get; set; }
        public decimal? DmgDiscartWeight { get; set; }
        public decimal? RfcPercentageVerySmall { get; set; }
        public decimal? RfcPercentageSmall { get; set; }

        public int? JabasRestant { get; set; }
    }
}
