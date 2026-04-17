using System.Collections.Generic;
using SunExpert.Security.Domain;
using SunExpert.Security.RepositoryInterface;
using SunExpert.Security.ServiceInterface;

namespace SunExpert.Security.Service
{
    public partial class SecurityService : ISecurityService
    {
        #region UserOtherApplication  
        public void SecUserCEByOtherApplication(SecUserCE obj)
        {
            using (ISecurityUoW uow = GetUoWInstance())
            {
                uow.SecurityRepository.SecUserCEByOtherApplication(obj);
            }
        }
        public List<SecUserCE> SecUserCEListByOtherApplication(SecUserCE obj)
        {
            List<SecUserCE> list;

            using (ISecurityUoW uow = GetUoWInstance())
            {
                list = uow.SecurityRepository.SecUserCEListByOtherApplication(obj);

            }
            return list;
        }
        #endregion
    }
}
