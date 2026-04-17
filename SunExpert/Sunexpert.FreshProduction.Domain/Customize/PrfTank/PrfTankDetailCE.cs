namespace Sunexpert.FreshProduction.Domain
{
    public class PrfTankDetailCE
    {
        public int TndID { get; set; }
        public int TnkID { get; set; }
        public int LytID { get; set; }
        public string TypeLayetteName { get; set; }
        public byte? TypeTimeHidro { get; set; }
        public string TypeTimeHidroName { get; set; }
        public byte TndPosition { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
    }
}
