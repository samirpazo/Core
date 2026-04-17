namespace SunExpert.Logistics.Domain
{
    public class LgsArticleCE
    {
        public string ArtCode { get; set; }
        public string ArtName { get; set; }
        public string ArtDescription { get; set; }
        public string UnitOfMeasuarement { get; set; }
        public string UserUnitOfMeasuarement { get; set; }
        public string ArtGroupName { get; set; }
        public string UserArtGroupName { get; set; }
        public string UserArtSubGroupName { get; set; }
        public decimal ArtStock { get; set; }
        public decimal ArtAvgPrice { get; set; }
        public string TaxCodeAP { get; set; }
        public string WhsCode { get; set; }
        public string WhsName { get; set; }
        public string UserPhysicalLocation { get; set; }
        public string LocPhysicalLocation { get; set; }
        public decimal LastPurPrice { get; set; }
        public string LastPurCurrency { get; set; }
        public byte? ArtStatus { get; set; }
        public byte? SecStatus { get; set; }
        public int? ArtDayUnlock { get; set; }
        public string U_SUN_RUBRO { get; set; }
        public string AccountName { get; set; }
        public string ItemGroupName { get; set; }



    }
}
