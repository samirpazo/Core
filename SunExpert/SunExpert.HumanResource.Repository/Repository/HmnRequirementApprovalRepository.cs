using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.HumanResource.Domain.Entity;
using System.Collections.Generic;

namespace SunExpert.HumanResource.Repository
{
    public partial class HumanResourceRepository
    {
        public DataTableAdapter HmnRequirementApproval_P(DataTableRequest dt)
        {
            return _DbContext.HmnRequirementApproval_P(dt);
        }

        public List<HmnRequirementApprovalCE> HmnRequirementApproval_L()
        {
            return _DbContext.HmnRequirementApproval_L();
        }

        public List<HmnRequirementApprovalCE> HmnRequirementApproval_ByReqID(int reqID)
        {
            return _DbContext.HmnRequirementApproval_ByReqID(reqID);
        }

        public void HmnRequirementApproval_Approve(HmnRequirementApproval requirementApproval)
        {
            _DbContext.HmnRequirementApproval_Approve(requirementApproval);
        }

        public void HmnRequirementApproval_SaveBatch(int reqID, string approvalsJson, int usrCreateID)
        {
            _DbContext.HmnRequirementApproval_SaveBatch(reqID, approvalsJson, usrCreateID);
        }

        public List<HmnRequirementApprovalCE> HmnRequirementApproval_GetCircuit(int reqID, int reqPstID)
        {
            return _DbContext.HmnRequirementApproval_GetCircuit(reqID, reqPstID);
        }
    }
}