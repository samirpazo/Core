using System;

namespace SunExpert.TechnicalAssistance.Domain.Filter
{
    public class ChartReportFilter
    {
        public ChartReportFilter() { }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }
}
