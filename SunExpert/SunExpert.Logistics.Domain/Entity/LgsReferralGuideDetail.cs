namespace SunExpert.Logistics.Domain.Entity
{
    public class LgsReferralGuideDetail
    {
        public int RgdID { get; set; }
        public int RegID { get; set; }
        public byte RgdLine { get; set; }
        public int? DocEntry { get; set; }
        public byte TypeDetail { get; set; }
        public string RgdDescription { get; set; }
        public string RgdUnitMeasurement { get; set; }
        //public byte TypeUnitMeasurement { get; set; }
        public decimal RgdQuantity { get; set; }
        public decimal RgdTotal { get; set; }
        public byte? SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }

        public virtual LgsReferralGuide LgsReferralGuide { get; set; }
    }
}
