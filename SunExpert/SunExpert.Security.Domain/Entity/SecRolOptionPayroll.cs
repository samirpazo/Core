using System;

namespace SunExpert.Security.Domain
{
    public partial class SecRolOptionPayroll
    {
        public int RopID { get; set; }
        public Nullable<int> RolID { get; set; }
        public Nullable<int> OptID { get; set; }
        public Nullable<byte> TypePayroll { get; set; }
        public Nullable<byte> SecStatus { get; set; }
    
        public virtual SecRol SecRol { get; set; }
    }
}
