using System;

namespace Sunexpert.Treasury.Domain.Entity
{
    public class TrsScheduledPayments
    {
        public int RcfID { get; set; }
        public string PrdCardCodeRc { get; set; }
        public string PrdCardNameRc { get; set; }
        public string TypeShipName { get; set; }
        public string RcfNumberReferralGuide { get; set; }
        public Decimal? AsgAmount { get; set; }
        public int PsgWeek { get; set; }
        public byte TypeShip { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
    }
}
