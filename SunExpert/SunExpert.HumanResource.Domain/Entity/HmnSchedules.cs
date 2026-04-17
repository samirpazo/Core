using System.Collections.Generic;

namespace SunExpert.HumanResource.Domain.Entity
{
    public class HmnSchedules
    {
        public int SdsID { get; set; }
        public string SdsSchedule { get; set; }
        public byte? SdsTypeSchedule { get; set; }
        public int UsrCreateID { get; set; }
        public byte? SecStatus { get; set; }
        public virtual List<HmnSchedulesDetail> itemsDetail { get; set; }
    }
}
