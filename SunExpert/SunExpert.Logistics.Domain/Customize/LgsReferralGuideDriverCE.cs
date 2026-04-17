namespace SunExpert.Logistics.Domain.Customize
{
    public class LgsReferralGuideDriverCE
    {
        public int RdrID { get; set; }
        public int RegID { get; set; }
        public byte RdrTypeDriver { get; set; }
        public string RdrTypeDriverName { get; set; }
        public string RdrLicense { get; set; }
        public byte TypeDocument { get; set; }
        public string RdrDocumentNumber { get; set; }
        public string RdrLastName { get; set; }
        public string RdrName { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
    }
}
