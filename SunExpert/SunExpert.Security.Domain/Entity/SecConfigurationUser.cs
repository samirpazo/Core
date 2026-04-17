using System;

namespace SunExpert.Security.Domain
{
    public class SecConfigurationUser
    {
        public int CfgID { get; set; }
        public string CfgDescription { get; set; }
        public byte CfgTheme { get; set; }
        public string CfgToolbar { get; set; }
        public string CfgNavigation { get; set; }
        public int? UsrID { get; set; }
        public byte SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }

        public DateTime SecCreate { get; set; }
        public DateTime SecUpdate { get; set; }

    }
}
