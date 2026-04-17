using System;

namespace SunExpert.ExternalTrade.Domain.Entity
{
    public class ExtCustomerContactEmail
    {
        public int CceID { get; set; }
        public int CctID { get; set; }
        public string CceEmail { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int UsrUpdateID { get; set; }
        public DateTime SecUpdate { get; set; }


        public virtual ExtCustomerContact ExtCustomerContact { get; set; }
    }
}
