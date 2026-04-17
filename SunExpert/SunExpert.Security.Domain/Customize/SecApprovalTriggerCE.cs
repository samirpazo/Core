namespace SunExpert.Security.Domain
{
    public class SecApprovalTriggerCE
    {
        public int AtgID { get; set; }
        public int AccID { get; set; }
        public int PstID { get; set; }
        public byte SecStatus { get; set; }
        public string PstName { get; set; }
        public string NtpFullName {  get; set; }
    }
}
