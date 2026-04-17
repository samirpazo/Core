using System.Collections.Generic;

namespace SunExpert.Security.Domain
{
    
    public partial class SecRol
    {        
        public SecRol()
        {
            this.SecRolOption = new HashSet<SecRolOption>();
            this.SecRolOptionTransaction = new HashSet<SecRolOptionTransaction>();
            this.SecRolOptionLevel = new HashSet<SecRolOptionLevel>();
            this.SecRolOptionPayroll = new HashSet<SecRolOptionPayroll>();
            this.SecRolOptionSpecial = new HashSet<SecRolOptionSpecial>();
            this.SecRolUser = new HashSet<SecRolUser>();
        }
    
        public int RolID { get; set; }
        public string RolName { get; set; }
        public byte SecStatus { get; set; }
        public virtual ICollection<SecRolOption> SecRolOption { get; set; }
        public virtual ICollection<SecRolOptionTransaction> SecRolOptionTransaction { get; set; }
        public virtual ICollection<SecRolOptionLevel> SecRolOptionLevel { get; set; }
        public virtual ICollection<SecRolOptionPayroll> SecRolOptionPayroll { get; set; }
        public virtual ICollection<SecRolOptionSpecial> SecRolOptionSpecial { get; set; }
        public virtual ICollection<SecRolUser> SecRolUser { get; set; }
    }
}
