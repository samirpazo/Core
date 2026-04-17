using System;

namespace SunExpert.TechnicalAssistance.Domain.Filter
{
    public class TasProducerContractFilter
    {
        public int? PrdID { get; set; }
        public DateTime? BeginDateContract { get; set; }
        public DateTime? EndDateContract { get; set; }
        public int? StatusContract { get; set; }
    }
}
