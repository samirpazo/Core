namespace Sunexpert.FreshProduction.Domain
{
    public class PrfLotProdSupplyPalletArmedCE
    {
        public int LppID { get; set; }
        public int RcfID { get; set; }
        public byte TypePallet { get; set; }
        public byte TypeCaliber { get; set; }
        public byte? TypeDestiny { get; set; }
        public int LppQuantityJaba { get; set; }
        public byte TypeCrop { get; set; }
        public byte TypeCultive { get; set; }
        public int VrtID { get; set; }
        public byte LppState { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public byte? Flag { get; set; }
        public byte LppPositionInitial { get; set; }
        public byte LppPositionFin { get; set; }
        public int PrsID { get; set; }

        public byte xxTypeCrop { get; set; }
        public byte? LppMixed { get; set; }
        public int LlpID { get; set; }
        public byte? TypeCaliberForMixed { get; set; }

        //samir tarimas
        public int? ScfId { get; set; }
        public int? CptID { get; set; }
        public byte? TypeBsnLine { get; set; }
        public byte? TypeDestinyPrecise { get; set; }

    }
}
