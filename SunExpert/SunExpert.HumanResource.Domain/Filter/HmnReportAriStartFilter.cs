using System;

namespace SunExpert.HumanResource.Domain
{
    public class HmnReportAriStartFilter
    {
        public DateTime? BeginDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int? Status { get; set; }
        public int? AreID { get; set; }
        public int? TypeTurno { get; set; }
        public int? GngID { get; set; }
        public int? TypePayroll { get; set; }
        public string Search { get; set; }

    }
}
