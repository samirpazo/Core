namespace SunExpert.HumanResource.Domain
{
    public partial class HmnBackgroundDetail
    {
        public int BgdID { get; set; }
        public int BgrID { get; set; }
        public byte TypeBackground { get; set; }
        public byte TypeQualification { get; set; }
        public decimal BgdPercent { get; set; }
        public string BgdObservation { get; set; }
        public System.DateTime BgdDate { get; set; }
        public byte SecStatus { get; set; }

        public virtual HmnBackground HmnBackground { get; set; }
    }
}
