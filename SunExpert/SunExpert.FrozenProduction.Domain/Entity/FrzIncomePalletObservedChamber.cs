namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzIncomePalletObservedChamber
    {
        public int? PocID { get; set; }
        public int? CipID { get; set; }
        public int? CdtID { get; set; }
        public int? PapID { get; set; }
        public int? CdlID { get; set; }
        public byte? PocStatus { get; set; }

        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        /* public int UsrUpdateID { get; set; }*/
        public int UsrUpdateID { get; set; }
    }
}
