namespace SunExpert.Security.Domain
{
    using System;

    public partial class SecUserOptionSpecialPermission
    {
        public int UosID { get; set; }
        public int UsoID { get; set; }
        public int OspID { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }

        public virtual SecOptionSpecialPermission SecOptionSpecialPermission { get; set; }

        public virtual SecUserOption SecUserOption { get; set; }
    }
}
