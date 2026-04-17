namespace SunExpert.Logistics.Domain.Customize
{
    public class LgsReferralGuideDetailCE
    {
        public int RgdID { get; set; }
        public int RegID { get; set; }
        public byte? RgdLine { get; set; }
        public int? DocEntry { get; set; }
        public byte TypeDetail { get; set; }
        public string RgdDescription { get; set; }
        public string RgdUnitMeasurement { get; set; }
        public decimal? RgdQuantity { get; set; }
        public decimal? RgdTotal { get; set; }
        public byte? SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }

        public string RgdUnitMeasurementName { get; set; }


        public virtual LgsReferralGuideCE LgsReferralGuide { get; set; }
    }
}
