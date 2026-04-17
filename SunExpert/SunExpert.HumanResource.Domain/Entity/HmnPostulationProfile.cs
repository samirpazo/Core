namespace SunExpert.HumanResource.Domain
{
    public partial class HmnPostulationProfile
    {
        public int PopID { get; set; }
        public int PspID { get; set; }
        public int PprID { get; set; }
        public byte PopQualification { get; set; }
        public byte SecStatus { get; set; }

        public virtual HmnPostulationPosition HmnPostulationPosition { get; set; }
    }
}
