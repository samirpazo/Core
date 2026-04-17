using System;

namespace SunExpert.HumanResource.Domain
{
    public class HmnContractReportFilter
    {
        public DateTime? AmsBeginDate { get; set; }
        public DateTime? AmsEndDate { get; set; }
        public byte? TypeOccupationalCategory { get; set; }
        public byte? AmsStatus { get; set; }
        public int? AreID { get; set; }

    }
}
