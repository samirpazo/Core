namespace SunExpert.Logistics.Domain.Entity
{
    public class LgsReferralGuideDriver
    {
        public int RdrID { get; set; }
        public int RegID { get; set; }
        public byte RdrTypeDriver { get; set; }
        public string RdrLicense { get; set; }
        public byte TypeDocument { get; set; }
        public string RdrDocumentNumber { get; set; }
        public string RdrLastName { get; set; }
        public string RdrName { get; set; }
        public int SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }

        public virtual LgsReferralGuide LgsReferralGuide { get; set; }
    }
}
