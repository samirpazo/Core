namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzMaturationEnvironmentEntryPallet
    {
        public int MapID { get; set; }
        public int LlpID { get; set; }
        public int MamID { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }
        public byte? TypeStateMp { get; set; }
    }
}
