namespace SunExpert.TechnicalAssistance.Domain
{
    public class TasTransportPaymentAditional
    {
        public int TrcID { get; set; }
        public int PymID { get; set; }
        public byte TypeCoste { get; set; }
        public byte TypeShip { get; set; }
        public string TrcPlate { get; set; }
        public decimal TrcPrice { get; set; }
        public int TrcWeek { get; set; }
        public string TrcObservation { get; set; }
        public string TrcNumberHarvestGuide { get; set; }
        public string TrcNumberReferralGuide { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
    }
}
