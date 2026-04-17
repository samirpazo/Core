using System;

namespace SunExpert.Security.Domain
{
    public class SecUserOptionTransactionCE
    {
        public int UotID { get; set; }
        public int UsoID { get; set; }
        public byte TypeOperation { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }

        public virtual SecUserOption SecUserOption { get; set; }
    }
}
