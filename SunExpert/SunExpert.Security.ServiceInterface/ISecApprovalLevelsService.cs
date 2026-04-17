using System.Collections.Generic;
using SunExpert.Helper.Plugin;
using SunExpert.Security.Domain;

namespace SunExpert.Security.ServiceInterface
{
    public partial interface ISecurityService
    {
        DataTableAdapter SecApprovalLevelsByPagination(DataTableRequest dt);
        SecApprovalLevels SecApprovalLevelsInsert(SecApprovalLevels alv, int usrCreate);
        SecApprovalLevels SecApprovalLevelsUpdate(SecApprovalLevels alv, int usrUpdate);
        List<SecApprovalLevelsCE> SecApprovalLevelsByDocument(SecApprovalTransactionCE obj);

    }
}
