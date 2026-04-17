namespace SunExpert.HumanResource.Domain
{
    public class HmnPaymentSlideConfirmedFilter
    {
        public string Search { get; set; }
        public byte? StatusReceived { get; set; } = 0;
        public int? SearchAreaID { get; set; }
        public int? TypeTurno { get; set; }
        public int? GngID { get; set; }
        public int? TypePayroll { get; set; }
        public string PspWeek { get; set; }
        public string PspMonth { get; set; }
        public int? PspYear { get; set; }
        public string PspTypeName { get; set; }
        public string TypePayrollIds { get; set; }
    }
}
