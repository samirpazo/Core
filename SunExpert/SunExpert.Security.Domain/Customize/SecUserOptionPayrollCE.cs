using System;

namespace SunExpert.Security.Domain
{
    public class SecUserOptionPayrollCE
    {
        public int UopID { get; set; }

        public int UsoID { get; set; }

        public byte TypePayroll { get; set; }
        public string TypePayrollText { get; set; }

        public byte SecStatus { get; set; }

        public int UsrCreateID { get; set; }

        public DateTime SecCreate { get; set; }

        public int? UsrUpdateID { get; set; }

        public DateTime? SecUpdate { get; set; }

        public virtual SecUserOption SecUserOption { get; set; }
    }
}
