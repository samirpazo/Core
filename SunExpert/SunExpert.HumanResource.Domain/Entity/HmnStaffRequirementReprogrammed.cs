namespace SunExpert.HumanResource.Domain
{
    public partial class HmnStaffRequirementReprogrammed
    {
        public int SreID { get; set; }
        public byte SrrOrder { get; set; }
        public System.DateTime SrrBeginDate { get; set; }
        public System.DateTime SrrEndDate { get; set; }
        public string SrrObservation { get; set; }
        public System.DateTime SrrDate { get; set; }
        public int UsrID { get; set; }
        public byte SecStatus { get; set; }
        public virtual HmnStaffRequirement HmnStaffRequirement { get; set; }
        //public virtual SecUser SecUser { get; set; }
    }
}
