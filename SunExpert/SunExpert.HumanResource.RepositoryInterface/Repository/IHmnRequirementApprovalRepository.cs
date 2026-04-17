using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.HumanResource.Domain.Entity;
using System.Collections.Generic;

namespace SunExpert.HumanResource.RepositoryInterface.Repository
{
    public partial interface IHumanResourceRepository
    {
        DataTableAdapter HmnRequirementApproval_P(DataTableRequest dt);
        List<HmnRequirementApprovalCE> HmnRequirementApproval_L();
        List<HmnRequirementApprovalCE> HmnRequirementApproval_ByReqID(int reqID);
        void HmnRequirementApproval_Approve(HmnRequirementApproval requirementApproval);
        void HmnRequirementApproval_SaveBatch(int reqID, string approvalsJson, int usrCreateID);
        List<HmnRequirementApprovalCE> HmnRequirementApproval_GetCircuit(int reqID, int reqPstID);
    }
}
