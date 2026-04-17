using System.Collections.Generic;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.HumanResource.Repository
{
    public partial class HumanResourceRepository
    {
        public DataTableAdapter HmnStaffingRequirement_P(DataTableRequest dt)
        {
            return _DbContext.HmnStaffingRequirement_P(dt);
        }

        public List<HmnStaffingRequirementCE> HmnStaffingRequirement_L()
        {
            return _DbContext.HmnStaffingRequirement_L();
        }

        public HmnStaffingRequirementCE HmnStaffingRequirement_ByReqID(int reqID)
        {
            return _DbContext.HmnStaffingRequirement_ByReqID(reqID);
        }

    }
}