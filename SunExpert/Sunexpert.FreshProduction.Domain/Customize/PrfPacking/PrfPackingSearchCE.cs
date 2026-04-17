namespace Sunexpert.FreshProduction.Domain
{
    public class PrfPackingSearchCE
    {

        public int? UwoOrderProductionID { get; set; }
        public string UwoCustomerID { get; set; }
        public string UwoCustomerName { get; set; }
        public string UwoMaterialListID { get; set; }
        public string UwoMaterialListName { get; set; }
        public int? UwoMaterialListNumberBoxes { get; set; }
        public decimal UwoFruitxBoxe { get; set; }
        public int? UwoQuantityPallet { get; set; }
        public string UwoLinePackingID { get; set; }
        public byte? TypeCultive { get; set; }
        public byte? TypeCrop { get; set; }
        public string TypeCultiveName { get; set; }
        public string TypeCropName { get; set; }
        public string OwoStatus { get; set; }
        public string UfdStatusSAP { get; set; }
        public string UfdProductionCenter { get; set; }
        public string UfdProductionCenterID { get; set; }
        public decimal? UwoPlannedQty { get; set; }
        public string UwoPlantProcessing { get; set; }
        public decimal? NumInSale { get; set; }
        public decimal? NumInSaleString { get; set; }
    }
}
