namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzMaturationChamberEntryPallet
    {
        public int McpID { get; set; }
        public int LlpID { get; set; }
        public int CchID { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }
        public byte? TypeStateMp { get; set; }
    }
}
