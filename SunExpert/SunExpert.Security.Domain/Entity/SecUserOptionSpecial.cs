using System;
using System.Collections.Generic;

namespace SunExpert.Security.Domain
{ 
    public partial class SecUserOptionSpecial
    {
        public int UosID { get; set; }
        public int OspID { get; set; }
        public Nullable<System.DateTime> UosDate { get; set; }
        public byte SecStatus { get; set; }
        public Nullable<int> UsrID { get; set; }
    
        public virtual SecOptionSpecial SecOptionSpecial { get; set; }
        public virtual SecUser SecUser { get; set; }
    }
}
