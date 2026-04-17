using System;

namespace SunExpert.Security.Domain
{
    public class SecApprovalLevels
    {
        public int AlvID { get; set; }
        public int AccID { get; set; }
        public int PstID { get; set; }
        public int UsrID {  get; set; }
        public byte SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public byte TypeLevel { get; set; }
        public DateTime SecCreate { get; set; }
        public DateTime SecUpdate { get; set; }

    }
}
