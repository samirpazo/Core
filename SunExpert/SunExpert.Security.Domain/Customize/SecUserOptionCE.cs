using System;
using System.Collections.Generic;

namespace SunExpert.Security.Domain
{
    public class SecUserOptionCE
    {
        public SecUserOptionCE()
        {
            SecUserOptionArea = new HashSet<SecUserOptionAreaCE>();
            SecUserOptionLevel = new HashSet<SecUserOptionLevelCE>();
            SecUserOptionPayroll = new HashSet<SecUserOptionPayrollCE>();
            SecUserOptionSpecialPermission = new HashSet<SecUserOptionSpecialPermissionCE>();
            SecUserOptionTransaction = new HashSet<SecUserOptionTransactionCE>();
        }

        public int UsoID { get; set; }
        public int UsrID { get; set; }
        public int OptID { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
        public virtual SecOption SecOption { get; set; }
        public virtual SecUser SecUser { get; set; }


        public virtual ICollection<SecUserOptionAreaCE> SecUserOptionArea { get; set; }
        public virtual ICollection<SecUserOptionLevelCE> SecUserOptionLevel { get; set; }
        public virtual ICollection<SecUserOptionPayrollCE> SecUserOptionPayroll { get; set; }
        public virtual ICollection<SecUserOptionSpecialPermissionCE> SecUserOptionSpecialPermission { get; set; }
        public virtual ICollection<SecUserOptionTransactionCE> SecUserOptionTransaction { get; set; }
    }
}
