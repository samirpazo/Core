namespace SunExpert.Security.Domain
{
    using System;
    using System.Collections.Generic;

    public class SecOption
    {

        public SecOption()
        {
            SecOptionChild = new HashSet<SecOption>();
            SecOptionLevel = new HashSet<SecOptionLevel>();
            SecOptionSpecialPermission = new HashSet<SecOptionSpecialPermission>();
            SecOptionTransaction = new HashSet<SecOptionTransaction>();
            //SecUserOption = new HashSet<SecUserOption>();
        }

        public int OptID { get; set; }

        public byte TypeOption { get; set; }

        public string OptCode { get; set; }

        public string OptName { get; set; }

        public string OptIcon { get; set; }

        public int? OptParent { get; set; }

        public byte OptOrder { get; set; }

        public byte SecStatus { get; set; }

        public int UsrCreateID { get; set; }

        public DateTime SecCreate { get; set; }

        public int? UsrUpdateID { get; set; }

        public DateTime? SecUpdate { get; set; }
        public virtual SecOption SecOptionParent { get; set; }

        public virtual ICollection<SecOption> SecOptionChild { get; set; }

        public virtual ICollection<SecOptionLevel> SecOptionLevel { get; set; }
        public virtual ICollection<SecOptionSpecialPermission> SecOptionSpecialPermission { get; set; }
        public virtual ICollection<SecOptionTransaction> SecOptionTransaction { get; set; }

        //public virtual ICollection<SecUserOption> SecUserOption { get; set; }

        public bool OptShowMobile { get; set; }
    }
}
