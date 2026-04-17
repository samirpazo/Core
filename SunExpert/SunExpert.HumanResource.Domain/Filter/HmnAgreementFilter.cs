using System;

namespace SunExpert.HumanResource.Domain
{
    public class HmnAgreementFilter
    {
        public DateTime? AgtBeginDate { get; set; }
        public DateTime? AgtEndDate { get; set; }
        public byte? TypeOccupationalCategory { get; set; }
        public byte? AgtStatus { get; set; }
        public int? AreID { get; set; }
        public byte? AgtAll { get; set; }

    }
}
