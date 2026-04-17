namespace SunExpert.Security.Domain
{
    using System;

    public partial class SecOptionLevel
    {
        public SecOptionLevel()
        {
            //SecUserOptionLevel = new HashSet<SecUserOptionLevel>();
        }

        public int OlvID { get; set; }

        public int OptID { get; set; }

        public byte TypeLevel { get; set; }

        public byte SecStatus { get; set; }

        public int UsrCreateID { get; set; }

        public DateTime SecCreate { get; set; }

        public int? UsrUpdateID { get; set; }

        public DateTime? SecUpdate { get; set; }

        public virtual SecOption SecOption { get; set; }

        //public virtual ICollection<SecUserOptionLevel> SecUserOptionLevel { get; set; }
    }
}
