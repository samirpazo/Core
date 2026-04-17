namespace SunExpert.Logistics.Domain.Customize
{
    public class LgsReferralGuideVehicleCE
    {
        public int RgvID { get; set; }
        public int RegID { get; set; }
        public byte RgvTypeVehicle { get; set; }
        public string RgvTypeVehicleName { get; set; }
        public string RgvPlate { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
    }
}
