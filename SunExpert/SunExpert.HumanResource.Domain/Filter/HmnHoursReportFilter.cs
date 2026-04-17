using System;

namespace SunExpert.HumanResource.Domain
{
    public class HmnHoursReportFilter
    {
        public DateTime? HrtBeginDate { get; set; }
        public DateTime? HrtEndDate { get; set; }
        public int? AreID { get; set; }
        public string HrtDocument { get; set; }
        public object dataHoursReport { get; set; }
        public string EmailBody { get; set; }
        public string Affair { get; set; }
    }
}
