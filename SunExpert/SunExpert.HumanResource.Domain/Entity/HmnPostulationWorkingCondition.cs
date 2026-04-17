namespace SunExpert.HumanResource.Domain
{
    public partial class HmnPostulationWorkingCondition
    {
        public int PocID { get; set; }
        public int PspID { get; set; }
        public int PwcID { get; set; }
        public byte PocQualification { get; set; }
        public byte SecStatus { get; set; }

        public virtual HmnPostulationPosition HmnPostulationPosition { get; set; }
    }
}
