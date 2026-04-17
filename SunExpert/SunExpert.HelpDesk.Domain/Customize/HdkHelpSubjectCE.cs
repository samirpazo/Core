namespace SunExpert.HelpDesk.Domain.Customize
{
    public class HdkHelpSubjectCE
    {
        public int HpcID { get; set; }
        public string HpcSubject { get; set; }
        public byte TypeStatus { get; set; }
        public string TypeStatusName { get; set; }
        public string TypeStatusColor { get; set; }
        public string HpcDescription { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
    }
}
