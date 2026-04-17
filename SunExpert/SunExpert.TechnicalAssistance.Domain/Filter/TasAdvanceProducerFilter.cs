using System;

namespace SunExpert.TechnicalAssistance.Domain
{
    public class TasAdvanceProducerFilter
    {
        public int? AdpID { get; set; }
        public int? UsrID { get; set; } 
        public int? PrdID { get; set; }
        public DateTime? BeginDate { get; set; }
        public DateTime? EndDate { get; set; }

        public int? AreID { get; set; }
        public byte? TypeRequirement { get; set; }
        public byte? AdpStatus { get; set; }
        public int? CmaID { get; set; }
        public int? PstID { get; set; }
        public byte? AtsStatus { get; set; }
        public byte? TypeApproval { get; set; }

    }
}
