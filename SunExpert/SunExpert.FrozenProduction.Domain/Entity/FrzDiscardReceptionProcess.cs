using System;

namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzDiscardReceptionProcess
    {
        public int DrpID { get; set; }
        public int FprID { get; set; }
        public DateTime DrpDate { get; set; }
        public byte TypeDiscard { get; set; }
        public decimal DrpDiscardWeight { get; set; }
        public int DrpAmountJaba { get; set; }
        public byte DrpStatus { get; set; }
        public byte SecStatus { get; set; }
        public DateTime SecCreate { get; set; }
        public DateTime SecUpdate { get; set; }
        public int UsrUpdateID { get; set; }
        public int UsrCreateID { get; set; }

        public virtual FrzProcessRegistration DataProcessRegistration { get; set; }
    }
}
