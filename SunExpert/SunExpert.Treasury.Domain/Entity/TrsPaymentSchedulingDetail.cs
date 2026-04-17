using System;

namespace Sunexpert.Treasury.Domain.Entity
{
    public class TrsPaymentSchedulingDetail
    {
        public int PsgDId { get; set; }
        public int PsgId { get; set; }
        public int RcfID { get; set; }
        public string PrdCardCodeRc { get; set; }
        public string PrdCardNameRc { get; set; }
        public string RcfNumberReferralGuide { get; set; }
        public Decimal? AsgAmount { get; set; }
        public int PsgWeek { get; set; }
        public byte TypeShip { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public virtual TrsPaymentScheduling TrsPaymentScheduling { get; set; }
    }
}
