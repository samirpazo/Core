using System.Collections.Generic;
using SunExpert.HumanResource.Domain.Entity;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.HumanResource.ServiceInterface
{
    public partial interface IHumanResourceService
    {
        HmnStaffingRequirement HmnStaffingRequirement_Save(HmnStaffingRequirement obj);
        DataTableAdapter HmnStaffingRequirement_P(DataTableRequest dt);
        List<HmnStaffingRequirementCE> HmnStaffingRequirement_L();

        HmnStaffingRequirementCE HmnStaffingRequirement_ByReqID(int ReqID);
    }
}