namespace SunExpert.Logistics.Domain.Customize
{
    public class LgsRequirementBlockCE
    {
        public int? UsrID { get; set; }
        public int ReqID { get; set; }
        public int DerID { get; set; }
        public int ReqIDPurchase { get; set; }
        public int DerIDPurchase { get; set; }
        public string UnitMeasurement { get; set; }
        public int CceID { get; set; }
        public string CceName { get; set; }
        public int BslID { get; set; }
        public string BslName { get; set; }
        public byte TypeCost { get; set; }
        public string TypeCostName { get; set; }
        public string PrjCode { get; set; }
        public string PrjName { get; set; }
        public string ReqDocumentNumber { get; set; }
        public decimal DerQuantity { get; set; }
        public decimal ArtStock { get; set; }
        public string EntryMercad { get; set; }
        public string ArtCode { get; set; }
        public string DerDescription { get; set; }
        public byte? TypeInput { get; set; }
    }
}
