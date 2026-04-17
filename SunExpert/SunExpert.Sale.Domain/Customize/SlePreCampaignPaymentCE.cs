using System;

namespace SunExpert.Sale.Domain.Customize
{
    public class SlePreCampaignPaymentCE
    {
        public int PcpID { get; set; }
        public int CmpID { get; set; }
        public string PcpCustomerID { get; set; }
        public string PcpCustomerName { get; set; }
        public decimal PcpAmount { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
    }
}
