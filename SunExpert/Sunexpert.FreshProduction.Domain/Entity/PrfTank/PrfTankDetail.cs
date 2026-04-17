namespace Sunexpert.FreshProduction.Domain
{
    public class PrfTankDetail
    {
        public int TndID { get; set; }
        public int TnkID { get; set; }
        public int LytID { get; set; }
        public byte TypeTimeHidro { get; set; }
        public byte TndPosition { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }

        public virtual PrfTank PrfTank { get; set; }
    }
}
