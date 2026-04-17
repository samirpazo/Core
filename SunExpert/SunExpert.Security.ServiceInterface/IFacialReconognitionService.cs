using SunExpert.Helper.Plugin;
using SunExpert.Security.Domain.Entity;

namespace SunExpert.Security.ServiceInterface
{
    //internal interface ISecDesktopNotificationService
    public partial interface ISecurityService
    {
        DataTableAdapter HmnAgreementCritical_P(DataTableRequest dt);

        HmnAgreementCriticality HmnAgreementCritical_I(HmnAgreementCriticality crt);
    }
}
