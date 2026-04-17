namespace Sunexpert.FreshProduction.Domain
{
    public class PrfReceptionFreshTransportCE
    {
        public int RcfTptID { get; set; }
        public int? RcsTptID { get; set; }
        public int? RcfID { get; set; }
        public string TptEnrollment { get; set; }
        public string TptVehicle { get; set; }
        public string TptDriver { get; set; }
        public int? TptTon { get; set; }
        public byte? TypeLoad { get; set; }
        public string TypeLoadName { get; set; }
    }
}
