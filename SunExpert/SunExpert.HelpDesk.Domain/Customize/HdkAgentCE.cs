namespace SunExpert.HelpDesk.Domain.Customize
{
    public class HdkAgentCE
    {
        public int AgeID { get; set; }
        public int PrsID { get; set; }
        public int NtpID { get; set; }
        public string NtpFullName { get; set; }
        public string PrsDocumentNumber { get; set; }
        public int WkrID { get; set; }
        public int CtrID { get; set; }
        public string AgeEmail { get; set; }
        public string AgePhoneNumber { get; set; }
        public byte? AgeStatus { get; set; }
        public byte? SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
    }
}
