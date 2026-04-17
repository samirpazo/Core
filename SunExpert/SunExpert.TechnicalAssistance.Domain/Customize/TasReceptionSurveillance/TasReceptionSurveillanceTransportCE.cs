namespace SunExpert.TechnicalAssistance.Domain
{
    public class TasReceptionSurveillanceTransportCE
    {
        public int RcsTptID { get; set; }
        public int? TptId { get; set; }
        public int? HvsID { get; set; }
        public string TptEnrollment { get; set; }
        public string TptVehicle { get; set; }
        public string TptDriver { get; set; }
        public int? TptTon { get; set; }
        public byte? TypeLoad { get; set; }
        public string TypeLoadName { get; set; }

        //public int? TptFrmID { get; set; }
        //public string TptFrmName { get; set; }
        //public string TptNumberReferralGuide { get; set; }
    }
}
