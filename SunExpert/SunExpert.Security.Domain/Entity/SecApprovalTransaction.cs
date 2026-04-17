using System;

namespace SunExpert.Security.Domain
{
    public class SecApprovalTransaction
    {
        public int AtsID { get; set; }
        public byte TypeApproval { get; set; }
        public DateTime AtsDateTransaction { get; set; }
        public int PstID { get; set; }
        public byte SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }

        public DateTime SecCreate { get; set; }
        public DateTime SecUpdate { get; set; }
    }
}
