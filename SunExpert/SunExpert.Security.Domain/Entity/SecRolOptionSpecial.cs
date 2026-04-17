using System;

namespace SunExpert.Security.Domain
{
    public partial class SecRolOptionSpecial
    {
        public int RosID { get; set; }
        public Nullable<int> RolID { get; set; }
        public int OspID { get; set; }
        public Nullable<System.DateTime> UosDate { get; set; }
        public byte SecStatus { get; set; }
    
        public virtual SecRol SecRol { get; set; }
    }
}
