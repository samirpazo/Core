using System;
using SunExpert.Security.Domain;
using SunExpert.Security.RepositoryInterface;
using SunExpert.Security.ServiceInterface;

namespace SunExpert.Security.Service
{
    public partial class SecurityService : ISecurityService
    {
        public void SecServiceControlSave(SecServiceControl obj)
        {
            try
            {
                using (ISecurityUoW uow = GetUoWInstance())
                {
                    uow.Add<SecServiceControl>(obj);
                    uow.SaveChangesTransaction();
                }
            }
            catch (Exception e)
            {
                throw new Exception("[Security][ServiceControlSave] " + e.GetBaseException().Message);
            }
        }

        public SecServiceControl SecServiceControlByEnabledExecute(SecServiceControl obj)
        {
            using (ISecurityUoW uow = GetUoWInstance())
            {
                return uow.SecurityRepository.SecServiceControlByEnabledExecute(obj);
            }
        }
    }
}
