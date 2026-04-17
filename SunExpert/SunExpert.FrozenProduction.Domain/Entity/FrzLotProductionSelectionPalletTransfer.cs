namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzLotProductionSelectionPalletTransfer
    {

        public int LlpID { get; set; }
        public byte TypeDestinyOld { get; set; }
        public byte TypeDestinyNew { get; set; }
        public string LptObservations { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
    }
}
