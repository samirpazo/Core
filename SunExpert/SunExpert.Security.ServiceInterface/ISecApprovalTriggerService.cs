using SunExpert.Helper.Plugin;
using SunExpert.Security.Domain;

namespace SunExpert.Security.ServiceInterface
{
    public partial interface ISecurityService
    {
        DataTableAdapter SecApprovalTriggerByPagination(DataTableRequest dt);

        SecApprovalTrigger SecApprovalTriggerInsert(SecApprovalTrigger atg, int usrCreate);
        SecApprovalTrigger SecApprovalTriggerUpdate(SecApprovalTrigger atg, int usrUpdate);

    }
}
