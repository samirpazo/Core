namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzLotProductionSelectionPalletDefect
    {
        public int LpdID { get; set; }
        public int LlpID { get; set; }
        public int DfcID { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }
    }
}
