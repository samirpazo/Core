namespace Sunexpert.FreshProduction.Domain
{
    public class PrfAlbaranCE
    {

        public int? AlbID { get; set; } //Id Primario
        public int RcfID { get; set; } //Id Lote de Produccion
        public byte? TypeCultive { get; set; } //Cultivo: Mango, Palto
        public string TypeCultiveName { get; set; }
        public byte? TypeCrop { get; set; } //Tipo Cultivo: Organico, Convecional
        public string TypeCropName { get; set; }
        public int? VrtID { get; set; } //Id Variedad
        public string VrtName { get; set; }
        public double? AlbQuantityKg { get; set; } //Cantidad Kg
        public int? AlbQuantityFruit { get; set; } //Cantidad Fruta
        public byte? AlbStatusSap { get; set; }
        public bool? ExcludeIgv { get; set; }
        public byte? SecStatus { get; set; }
        public byte? RcfState { get; set; }
        public decimal? WbbGrossWeight { get; set; }
        public decimal? WbbNetWeight { get; set; }
        public decimal? WbbWeightAverage { get; set; }
        public int? AmountJabasWeigh { get; set; }

        //NUEVOS CAMPOS
        public string RcfNumberReferralGuide { get; set; }
        public string PrdCardNameResponsable { get; set; }
        public string PrdCardCodeResponsable { get; set; }
        public string RcfNumberHarvestGuide { get; set; }

        public decimal? AlbQuantityKgSend { get; set; }
        //END NUEVOS CAMPOS

    }
}
