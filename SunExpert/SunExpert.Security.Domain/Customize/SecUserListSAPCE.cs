namespace SunExpert.Security.Domain
{
    public class SecUserListSAPCE
    {
        public int? NtpID { get; set; }
        public int? PrsID { get; set; }
        public int? UsrID { get; set; }
        public string NtpFullName { get; set; }
        public string PrsDocumentNumber { get; set; }
        public string UserSunExpertYSigrehu { get; set; }
        public byte? UsrStatus { get; set; }
        public int? UssUserID { get; set; }
        public string UserSAP { get; set; }
        public string Locked { get; set; }
    }
}
