using System.Collections.Generic;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.HumanResource.RepositoryInterface.Repository
{
    public partial interface IHumanResourceRepository
    {
        DataTableAdapter HmnStaffingRequirement_P(DataTableRequest dt);
        List<HmnStaffingRequirementCE> HmnStaffingRequirement_L();
        HmnStaffingRequirementCE HmnStaffingRequirement_ByReqID(int reqID);
    }
}