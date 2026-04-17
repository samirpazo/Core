using System.Collections.Generic;
using SunExpert.Security.Domain.Customize;

namespace SunExpert.Security.Domain
{
    public class SecApplicationUserOptionAllowCE
    {
        public int? OptID { get; set; }
        public int? UsrID { get; set; }
        public int? UsoID { get; set; }
        public string OptCode { get; set; }
        // Allow
        public bool IsAllowAdd { get; set; }
        public bool IsAllowEdit { get; set; }
        public bool IsAllowDelete { get; set; }
        public bool IsAllowExport { get; set; }
        // Level
        public bool IsLevelAdmin { get; set; }
        public bool IsLevelManager { get; set; }
        public bool IsLevelBoss { get; set; }
        public bool IsLevelAssistant { get; set; }
        public bool IsLevelArea { get; set; }
        public List<GenAreaCE> AreasAllow { get; set; }
        public bool IsLevelPayroll { get; set; }
        public List<SecApplicationUserPayrollCE> PayrollsAllow { get; set; }
        public List<SecOptionSpecialPermissionCE> SpecialPermissionAllow { get; set; }
        public List<SecAlertCE> Alerts { get; set; }
    }
}
