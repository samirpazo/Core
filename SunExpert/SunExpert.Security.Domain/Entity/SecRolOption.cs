using System.Collections.Generic;

namespace SunExpert.Security.Domain
{
   public partial class SecRolOption
    {
        public SecRolOption()
        {
            this.SecRolOptionArea = new HashSet<SecRolOptionArea>();
        }
    
        public int RloID { get; set; }
        public int RolID { get; set; }
        public int OptID { get; set; }
        public byte SecStatus { get; set; }
    
        public virtual SecOption SecOption { get; set; }
        public virtual SecRol SecRol { get; set; }
        
        public virtual ICollection<SecRolOptionArea> SecRolOptionArea { get; set; }
    }
}
