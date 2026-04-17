using System;

namespace SunExpert.HumanResource.Domain
{
    public class HmnVacationsReportFilter
    {
        public DateTime? VcdBeginDate { get; set; }
        public DateTime? VcdEndDate { get; set; }
        public int? VcdYear { get; set; }
        public string EmailBody { get; set; }
        public string Affair { get; set; }
    }
}
