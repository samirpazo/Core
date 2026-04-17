namespace SunExpert.HelpDesk.Domain.Entity
{
    public class HdkHelpSubject
    {
        public int HpcID { get; set; }
        public string HpcSubject { get; set; }
        public byte TypeStatus { get; set; }
        public string HpcDescription { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
    }
}
