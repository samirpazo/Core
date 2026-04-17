using System.Collections.Generic;

namespace SunExpert.Security.Domain
{
    public partial class SecOptionSpecial
    {
        public SecOptionSpecial()
        {
            this.SecUserOptionSpecial = new HashSet<SecUserOptionSpecial>();
        }
    
        public int OspID { get; set; }
        public int OptID { get; set; }
        public string OspSpecialPermission { get; set; }
        public string OspSpecialObservation { get; set; }
        public byte SecStatus { get; set; }
    
        public virtual SecOption SecOption { get; set; }
        public virtual ICollection<SecUserOptionSpecial> SecUserOptionSpecial { get; set; }
    }
}
