using System.Collections.Generic;
using SunExpert.Security.Domain;

namespace SunExpert.Security.ServiceInterface
{
    public partial interface ISecurityService
    {
        #region UserOtherApplication  
        void SecUserCEByOtherApplication(SecUserCE obj);
        List<SecUserCE> SecUserCEListByOtherApplication(SecUserCE obj);
        #endregion

    }
}
