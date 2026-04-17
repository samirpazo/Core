using System;

namespace SunExpert.ExternalTrade.Domain.Entity
{
    public class ExtCustomerContactNotification
    {
        public int CcnID { get; set; }
        public int CctID { get; set; }
        public string CcnDestinationPort { get; set; }
        public string CcnName { get; set; }
        public string CcnAddress { get; set; }
        public string CcnTax { get; set; }
        public string CcnPhone { get; set; }
        public string CcnFax { get; set; }
        public string CcnNameContact { get; set; }
        public string CcnEmailContact { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int UsrUpdateID { get; set; }
        public DateTime SecUpdate { get; set; }


        public virtual ExtCustomerContact ExtCustomerContact { get; set; }
    }
}
