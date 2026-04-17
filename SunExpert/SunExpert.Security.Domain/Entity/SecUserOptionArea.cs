namespace SunExpert.Security.Domain
{
    using System;

    public partial class SecUserOptionArea
    {


        public int UoaID { get; set; }

        public int UsoID { get; set; }

        public int AreID { get; set; }

        public byte SecStatus { get; set; }

        public int UsrCreateID { get; set; }

        public DateTime SecCreate { get; set; }

        public int? UsrUpdateID { get; set; }

        public DateTime? SecUpdate { get; set; }

        public virtual SecUserOption SecUserOption { get; set; }
    }
}
