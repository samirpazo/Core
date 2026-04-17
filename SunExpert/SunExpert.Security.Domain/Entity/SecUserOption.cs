namespace SunExpert.Security.Domain
{
    using System;
    using System.Collections.Generic;

    public partial class SecUserOption
    {

        public SecUserOption()
        {
            SecUserOptionArea = new HashSet<SecUserOptionArea>();
            SecUserOptionLevel = new HashSet<SecUserOptionLevel>();
            SecUserOptionPayroll = new HashSet<SecUserOptionPayroll>();
            SecUserOptionSpecialPermission = new HashSet<SecUserOptionSpecialPermission>();
            SecUserOptionTransaction = new HashSet<SecUserOptionTransaction>();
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


        public virtual ICollection<SecUserOptionArea> SecUserOptionArea { get; set; }
        public virtual ICollection<SecUserOptionLevel> SecUserOptionLevel { get; set; }
        public virtual ICollection<SecUserOptionPayroll> SecUserOptionPayroll { get; set; }
        public virtual ICollection<SecUserOptionSpecialPermission> SecUserOptionSpecialPermission { get; set; }
        public virtual ICollection<SecUserOptionTransaction> SecUserOptionTransaction { get; set; }
    }
}
