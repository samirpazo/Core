using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.HumanResource.Domain.Entity
{
    public class HmnScheduleCacheDetailCE
    {
        public int CacheDetailID { get; set; }
        public int CacheID { get; set; }
        public int WkrID { get; set; }
        public DateTime ScheduleDate { get; set; }
        public string DetailType { get; set; }
        public DateTime? BeginDateTime { get; set; }
        public DateTime? EndDateTime { get; set; }
        public decimal HoursCalculated { get; set; }
        public int? BeginMarkingID { get; set; }
        public int? EndMarkingID { get; set; }
    }
}
