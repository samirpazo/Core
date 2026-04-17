namespace Sunexpert.FreshProduction.Domain
{
    public class PrfLotProdSupplyPallet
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

        //create pallet temp
        public int? CptID { get; set; }

        // si es creacion de reproceso 
        public byte? IsRework { get; set; }
    }
}
