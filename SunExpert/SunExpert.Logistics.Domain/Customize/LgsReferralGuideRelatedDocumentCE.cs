namespace SunExpert.Logistics.Domain.Customize
{
    public class LgsReferralGuideRelatedDocumentCE
    {
        public int RdoID { get; set; }
        public int RegID { get; set; }
        public byte RdoLine { get; set; }
        public byte TypeDocument { get; set; }
        public string TypeDocumentName { get; set; }
        public string RdoNumberDocument { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
    }
}
