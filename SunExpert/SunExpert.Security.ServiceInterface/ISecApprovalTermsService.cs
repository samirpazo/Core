using SunExpert.Helper.Plugin;
using SunExpert.Security.Domain;

namespace SunExpert.Security.ServiceInterface
{
    public partial interface ISecurityService
    {
        DataTableAdapter SecApprovalTermsByPagination(DataTableRequest dt);
        SecApprovalTerms SecApprovalTermsInsert(SecApprovalTerms atm, int usrCreate);
        SecApprovalTerms SecApprovalTermsUpdate(SecApprovalTerms atm, int usrUpdate);

    }
}
