namespace Sunexpert.FreshProduction.Domain
{
    public class PrfPackingLotProductionCE
    {
        public int RcfID { get; set; } //Lote de Produccion
        public byte TypeCultive { get; set; }
        public string TypeCultiveName { get; set; }
        public byte TypeCrop { get; set; }
        public string TypeCropName { get; set; }
        public int VrtID { get; set; }
        public string VrtName { get; set; }
        public byte TypeProcessingPlant { get; set; }
        public string TypeProcessingPlantName { get; set; }
        public byte? TypeBaler { get; set; }
        public string TypeBalerName { get; set; }
        public int FagID { get; set; }
        public string FagName { get; set; }


    }
}
