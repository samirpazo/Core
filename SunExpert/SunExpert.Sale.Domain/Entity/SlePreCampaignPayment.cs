using System;

namespace SunExpert.Sale.Domain.Entity
{
    public class SlePreCampaignPayment
    {
        public int PcpID { get; set; }
        public int CmpID { get; set; }
        public string PcpCustomerID { get; set; }
        public decimal PcpAmount { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int UsrUpdateID { get; set; }
        public DateTime SecUpdate { get; set; }
    }
}
