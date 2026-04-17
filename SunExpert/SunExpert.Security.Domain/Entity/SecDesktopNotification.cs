using System;

namespace SunExpert.Security.Domain.Entity
{
    public class SecDesktopNotification
    {

        public int SdnID { get; set; }

        public string SdnTitle { get; set; }
        public string SdnDescription { get; set; }
        public DateTime SdnDateEnd { get; set; }
        public byte SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime SecCreate { get; set; }
        public DateTime SecUpdate { get; set; }
    }
}
