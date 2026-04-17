using System;

namespace SunExpert.TechnicalAssistance.Domain.Filter
{
    public class TasVisitsToProducersFilter
    {
        public DateTime? BeginDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int? UsrID { get; set; }
    }
}
