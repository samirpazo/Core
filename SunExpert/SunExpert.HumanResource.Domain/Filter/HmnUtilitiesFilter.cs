using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.HumanResource.Domain.Filter
{
    public class HmnUtilitiesFilter
    {
        public DateTime? DateBegin { get; set; }
        public int? SecRegistrationStatus { get; set; }
        public int? SurPeriod { get; set; }
    }
}
