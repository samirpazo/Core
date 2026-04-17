using System;

namespace SunExpert.HumanResource.Domain.Entity
{
    public class HmnWeeklyProjection
    {
        public int WprID { get; set; }
        public int ReqID { get; set; }
        public int PdsID { get; set; }
        public int WprQuantityProject { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
    }
}