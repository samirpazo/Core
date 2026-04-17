using System;

namespace SunExpert.TechnicalAssistance.Domain
{
    public class TasPaymentScheduling
    {
        public int RcfID { get; set; }
        public string PrdCardCodeRc { get; set; }
        public string PrdCardNameRc { get; set; }
        public string RcfNumberReferralGuide { get; set; }
        public DateTime RcfDateReception { get; set; }
        public byte TypeShip { get; set; }
    }
}
