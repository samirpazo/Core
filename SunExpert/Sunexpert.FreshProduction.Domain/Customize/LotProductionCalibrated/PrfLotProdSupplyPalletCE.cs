namespace Sunexpert.FreshProduction.Domain
{
    public class PrfLotProdSupplyPalletCE
    {

        public int LppID { get; set; }
        public int RcfID { get; set; }
        public string RcfCode { get; set; }
        public byte TypePallet { get; set; }
        public string TypePalletName { get; set; }
        public string TypePalletHelper { get; set; }
        public byte TypeCaliber { get; set; }
        public string TypeCaliberName { get; set; }
        public byte? TypeDestiny { get; set; }
        public string TypeDestinyName { get; set; }
        public int LppQuantityJaba { get; set; }
        public byte? TypeCrop { get; set; }
        public string TypeCropName { get; set; }
        public byte TypeCultive { get; set; }
        public string TypeCultiveName { get; set; }
        public int VrtID { get; set; }
        public string VrtName { get; set; }
        public byte LppState { get; set; }
        public byte SecStatus { get; set; }
        public string LppPosition { get; set; }
        public int? PrsID { get; set; }
        public byte? TypeArea { get; set; }
        public byte? LppMixed { get; set; }
        public byte? TypeCaliberForMixed { get; set; }
        public string TypeCaliberForMixedName { get; set; }


        public int? CptID { get; set; }
        public byte? IsRework { get; set; }
        public byte? LppPositionInitial { get; set; }
        public byte? LppPositionFin { get; set; }
        



        //public int LpcdID { get; set; }
        //public int LpcID { get; set; }
        //public int LpcdQuanityJaba { get; set; }
        //public byte TypeCaliber { get; set; }
        //public string TypeCaliberName { get; set; }
        //public byte TypeDestiny { get; set; }
        //public string TypeDestinyName { get; set; }
        //public byte TypeCultive { get; set; }
        //public string TypeCultiveName { get; set; }
        //public byte TypeCrop { get; set; }
        //public string TypeCropName { get; set; }
        //public int VrtID { get; set; }
        //public string VrtName { get; set; }
        //public byte SecStatus { get; set; }
    }
}
