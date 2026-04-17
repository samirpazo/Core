using System;

namespace SunExpert.Security.Domain
{
    public class SecUserAudit
    {
        public int UsaID { get; set; }
        public string UsaLocalIP { get; set; }
        public string UsaPublicIP { get; set; }
        public string UsaHostName { get; set; }
        public string UsrName { get; set; }
        public int? UsrID { get; set; }
        public string SecToken { get; set; }
        public int? TypeStatus { get; set; }
        public int? TypeLogin { get; set; }
        public DateTime SecCreate { get; set; }


        public string UsaLocalIPNew { get; set; }
        public string UsaUsrWindowName { get; set; }

    }
}
