using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.HumanResource.Domain.Request
{
    public class ScheduleWorkerFromDates
    {
        public int WkrID { get; set; }
        public DateTime InitDate { get; set; }
        public DateTime EndDate { get; set; }
    }
}
