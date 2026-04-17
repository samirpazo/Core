using System;
using SunExpert.Security.Domain;
using SunExpert.Security.RepositoryInterface;
using SunExpert.Security.ServiceInterface;

namespace SunExpert.Security.Service
{
    public partial class SecurityService : ISecurityService
    {
        #region SecConfigurationUser
        public SecUserConfigurationCE SecConfigurationUser(int UsrID)
        {
            SecUserConfigurationCE dta = new SecUserConfigurationCE();
            using (ISecurityUoW uow = GetUoWInstance())
            {
                try
                {
                    dta = uow.SecurityRepository.SecConfigurationUser(UsrID);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return dta;
        }
        public SecConfigurationUser SecUserConfigurationInsert(SecConfigurationUser usr, int usrCreate)
        {
            usr.UsrCreateID = usrCreate;

            using (ISecurityUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.Add<SecConfigurationUser>(usr);
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }

            return usr;
        }
        public SecConfigurationUser SecConfigurationUserUpdate(SecConfigurationUser usr, int usrUpdate)
        {
            using (ISecurityUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.Attach<SecConfigurationUser>(usr);
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return usr;
        }
        #endregion
    }
}
