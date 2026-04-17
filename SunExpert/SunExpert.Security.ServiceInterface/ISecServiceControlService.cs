using SunExpert.Security.Domain;

namespace SunExpert.Security.ServiceInterface
{
    public partial interface ISecurityService
    {
        SecServiceControl SecServiceControlByEnabledExecute(SecServiceControl obj);
        void SecServiceControlSave(SecServiceControl obj);
    }
}
