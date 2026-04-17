namespace Sunexpert.FreshProduction.Domain
{
    public class PrfLotProdSupplyPalletTransfer
    {
        public int LlpID { get; set; }
        public byte TypeDestinyOld { get; set; }
        public byte TypeDestinyNew { get; set; }
        public byte ScfId { get; set; }
        public string LptObservations { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public byte TypeBsnLineOld { get; set; }
        public byte TypeBsnLineNew { get;set; }
    }
}
