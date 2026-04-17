namespace SunExpert.Security.Domain
{
    using System;

    public partial class SecOptionSpecialPermission
    {

        public SecOptionSpecialPermission()
        {
            //SecUserOptionSpecialPermission = new HashSet<SecUserOptionSpecialPermission>();
        }

        public int OspID { get; set; }

        public int OptID { get; set; }

        public string OspPermission { get; set; }

        public string OspDescription { get; set; }

        public byte SecStatus { get; set; }

        public int UsrCreateID { get; set; }

        public DateTime SecCreate { get; set; }

        public int? UsrUpdateID { get; set; }

        public DateTime? SecUpdate { get; set; }

        public virtual SecOption SecOption { get; set; }


        //public virtual ICollection<SecUserOptionSpecialPermission> SecUserOptionSpecialPermission { get; set; }
    }
}
