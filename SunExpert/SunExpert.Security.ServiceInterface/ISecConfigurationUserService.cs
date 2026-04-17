using SunExpert.Security.Domain;

namespace SunExpert.Security.ServiceInterface
{
    public partial interface ISecurityService
    {
        SecConfigurationUser SecUserConfigurationInsert(SecConfigurationUser usr, int usrCreate);
        SecConfigurationUser SecConfigurationUserUpdate(SecConfigurationUser obj, int usrCreate);
        SecUserConfigurationCE SecConfigurationUser(int UsrID);
    }
}
