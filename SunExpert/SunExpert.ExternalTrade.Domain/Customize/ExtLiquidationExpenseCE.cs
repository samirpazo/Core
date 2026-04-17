using System;

namespace SunExpert.ExternalTrade.Domain.Customize
{
    public class ExtLiquidationExpenseCE
    {
        public int EleID { get; set; }
        public string EleClientName { get; set; }
        public string EleNameExpense { get; set; }
        public decimal EleAmountExpense { get; set; }
        public byte SecStatus { get; set; }
        public DateTime SecCreate { get; set; }
        public DateTime SecUpdate { get; set; }
        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }

    }
}
