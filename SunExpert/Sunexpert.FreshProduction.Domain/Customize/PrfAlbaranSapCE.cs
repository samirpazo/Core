namespace Sunexpert.FreshProduction.Domain.Customize
{
    public class PrfAlbaranSapCE
    {
        public int? AlsID { get; set; } //Id Primario
        public int AlbID { get; set; } //Id Primario
        public int? RcfID { get; set; } //Id Lote de Produccion
        public byte? TypeCultive { get; set; } //Cultivo: Mango, Palto
        public byte? TypeCrop { get; set; } //Tipo Cultivo: Organico, Convecional
        public double? AlsQuantityKg { get; set; } //Cantidad Kg
        public int? AlsQuantityFruit { get; set; } //Cantidad Fruta
        public decimal? AlsAverageJaba { get; set; }
        public int? VrtID { get; set; } //Id Variedad
        public bool? ExcludeIgv { get; set; }
        public byte? SecStatus { get; set; }
        public byte? AlsStatusSap { get; set; }
        public int? UsrCreateID { get; set; }
        public byte? SAP { get; set; }
        public byte? enabledSAP { get; set; }
        public decimal? WbbGrossWeight { get; set; }
        public decimal? WbbNetWeight { get; set; }
        public decimal? RcfWeightGuide { get; set; }
        public decimal? WbbWeightAverage { get; set; }
        public int? AmountJabasWeigh { get; set; }
        public string RcfNumberReferralGuide { get; set; }
        public string PrdCardNameResponsable { get; set; }
        public string PrdCardCodeResponsable { get; set; }
        public string RcfNumberHarvestGuide { get; set; }
        public string TypeCropName { get; set; }
        public string TypeCultiveName { get; set; }
        public string VrtName { get; set; }
        public decimal? AlsQuantityKgSend { get; set; }
    }
}
