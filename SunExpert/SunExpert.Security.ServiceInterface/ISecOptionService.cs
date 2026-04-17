using System.Collections.Generic;
using SunExpert.Security.Domain;

namespace SunExpert.Security.ServiceInterface
{
    public partial interface ISecurityService
    {
        #region SecOption
        List<SecOption> SecOptions(byte secStatus);
        SecOption SecOption(int optID);
        SecOption SecOptionInsert(SecOption opt, int usrCreate);
        SecOption SecOptionUpdate(SecOption opt, int usrUpdate);
        List<SecOption> SecOptionUpdate(List<SecOption> list, int usrUpdate);
        List<SecOption> SecOptionsByUserMenu(int usrID, bool showMobile);
        #endregion
    }
}
