namespace SunExpert.General.Domain
{
    public class GenPositionBackgroundCE
    {
        public int PbgID { get; set; }
        public int PstID { get; set; }
        public byte TypeBackground { get; set; }
        public string TypeBackgroundText { get; set; }
        public string PbgDescription { get; set; }
        public decimal PbgPercentage { get; set; }
        public byte PbgStatus { get; set; }
        public byte SecStatus { get; set; }
    }
}
