namespace Sunexpert.Treasury.Domain.Customize
{
    public class TrsPaymentSchedulingCE
    {
        public int PsgId { get; set; }
        public string PsgDate { get; set; }
        public int PsgAmount { get; set; }
        public string PsgAccount { get; set; }
        public int PsgWeek { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
    }
}
