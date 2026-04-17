using System;

namespace SunExpert.Security.Domain
{
    public class SecUserSAP
    {
        public int UsrID { get; set; }
        public int UssID { get; set; }
        public byte UssIsDefault { get; set; }
        public byte SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }

        public virtual SecSAP SecSAP { get; set; }
    }
}
