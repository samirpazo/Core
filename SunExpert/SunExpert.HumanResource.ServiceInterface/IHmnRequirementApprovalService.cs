using System.Collections.Generic;
using SunExpert.HumanResource.Domain.Entity;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.HumanResource.ServiceInterface
{
    public partial interface IHumanResourceService
    {
        HmnRequirementApproval HmnRequirementApproval_Save(HmnRequirementApproval obj);
        DataTableAdapter HmnRequirementApproval_P(DataTableRequest dt);
        List<HmnRequirementApprovalCE> HmnRequirementApproval_L();
        List<HmnRequirementApprovalCE> HmnRequirementApproval_ByReqID(int reqID);
        void HmnRequirementApproval_SaveBatch(int reqID, string approvalsJson, int usrCreateID);
        void HmnRequirementApproval_Approve(HmnRequirementApproval requirementApproval);
        List<HmnRequirementApprovalCE> HmnRequirementApproval_GetCircuit(int reqID, int reqPstID);
    }
}
