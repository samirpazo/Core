using System;

namespace SunExpert.HumanResource.Domain
{
    public class HmnCreationPeriodsFilter
    {
        public DateTime? PdsDateBegin { get; set; }
        public DateTime? PdsDateEnd { get; set; }
        public int? PdsType { get; set; }

    }
}
