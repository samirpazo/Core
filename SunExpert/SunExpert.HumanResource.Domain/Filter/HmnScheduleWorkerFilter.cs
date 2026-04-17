using System;

namespace SunExpert.HumanResource.Domain.Filter
{
    public class HmnScheduleWorkerFilter
    {
        public int WkrID { get; set; }
        public DateTime? SdwDateIni { get; set; }
        public DateTime? SdwDateEnd { get; set; }
    }
}
