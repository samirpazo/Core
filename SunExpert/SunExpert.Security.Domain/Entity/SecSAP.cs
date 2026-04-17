using System;
using System.Collections.Generic;

namespace SunExpert.Security.Domain
{
    public class SecSAP
    {
        public SecSAP()
        {
            SecUserSAPs = new HashSet<SecUserSAP>();
        }
        public int UssID { get; set; }
        public int UssUserID { get; set; }
        public string UssUserCode { get; set; }
        public string UssPassword { get; set; }
        public string UssDatabase { get; set; }
        public byte SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }

        public virtual ICollection<SecUserSAP> SecUserSAPs { get; set; }
    }
}
