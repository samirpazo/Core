namespace SunExpert.Security.Domain
{
    using System;
    public partial class SecUserOptionLevel
    {
        public int UolID { get; set; }

        public int UsoID { get; set; }

        public byte TypeLevel { get; set; }

        public byte SecStatus { get; set; }

        public int UsrCreateID { get; set; }

        public DateTime SecCreate { get; set; }

        public int? UsrUpdateID { get; set; }

        public DateTime? SecUpdate { get; set; }

        public virtual SecUserOption SecUserOption { get; set; }
    }
}
