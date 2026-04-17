using SunExpert.Helper.Plugin;
using SunExpert.Security.Domain;

namespace SunExpert.Security.ServiceInterface
{
    public partial interface ISecurityService
    {
        DataTableAdapter SecApprovalCircuitByPagination(DataTableRequest dt);
        SecApprovalCircuit SecApprovalCircuitInsert(SecApprovalCircuit acc, int usrCreate);
        SecApprovalCircuit SecApprovalCircuitUpdate(SecApprovalCircuit acc, int usrUpdate);
        DataTableAdapter SecApprovalCircuitByPosition_P(DataTableRequest dt);
        DataTableAdapter SecApprovalCircuitCE_S(DataTableRequest dr);

    }
}
