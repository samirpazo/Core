namespace SunExpert.TechnicalAssistance.Domain.Customize
{
    public class TasAsignmentSuperviceForemanCE
    {
        public int PrsID { get; set; }
        public int? NtpForemanID { get; set; }
        public int? CtrID { get; set; }
        public string Worker { get; set; }
        public string SupervisorName { get; set; }
        public string Supervice { get; set; }

        public int? AsfID { get; set; }
        public int? NtpSuperviceID { get; set; }
        public string Resultado { get; set; }
        //public int? NtpForemanID { get; set; }
    }
}
