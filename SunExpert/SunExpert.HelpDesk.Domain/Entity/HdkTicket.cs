namespace SunExpert.HelpDesk.Domain.Entity
{
    public class HdkTicket
    {
        public int TckID { get; set; }
        public byte TypeState { get; set; }
        public byte TypeTask { get; set; }
        public int AreID { get; set; }
        public int PrsID { get; set; }
        public int NtpID { get; set; }
        public string PrsDocumentNumber { get; set; }
        public string TckTitle { get; set; }
        public string TckDescription { get; set; }
        public int AgeID { get; set; }
        public byte TckStatus { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }
    }
}
