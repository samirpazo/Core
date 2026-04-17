namespace SunExpert.Logistics.Domain.Entity
{
    public class LgsReferralGuideVehicle
    {
        public int RgvID { get; set; }
        public int RegID { get; set; }
        public byte RgvTypeVehicle { get; set; }
        public string RgvPlate { get; set; }
        public int SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }

        public virtual LgsReferralGuide LgsReferralGuide { get; set; }
    }
}
