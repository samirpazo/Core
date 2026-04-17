namespace SunExpert.HumanResource.Domain.Filter
{
    public class HmnStaffingRequirementFilter
    {
        public bool? IsAdmin { get; set; } = false;
        public int? UsrCreateID { get; set; }
        public int? PstID { get; set; }
    }
}