namespace SunExpert.Security.Domain
{
    using System;

    public partial class SecOptionTransaction
    {

        public SecOptionTransaction()
        {
            //SecUserOptionTransaction = new HashSet<SecUserOptionTransaction>();
        }


        public int OttID { get; set; }

        public int OptID { get; set; }

        public byte TypeOperation { get; set; }

        public byte SecStatus { get; set; }

        public int UsrCreateID { get; set; }

        public DateTime SecCreate { get; set; }

        public int? UsrUpdateID { get; set; }

        public DateTime? SecUpdate { get; set; }

        public virtual SecOption SecOption { get; set; }


        //public virtual ICollection<SecUserOptionTransaction> SecUserOptionTransaction { get; set; }
    }
}
