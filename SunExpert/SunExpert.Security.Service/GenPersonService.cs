using System;
using SunExpert.Security.Domain;
using SunExpert.Security.RepositoryInterface;

namespace SunExpert.Security.Service
{
    public partial class SecurityService
    {
        #region GenPerson
        public GenPersonCE GenPersonCEByUserInfo(int usrID)
        {
            GenPersonCE obj = new GenPersonCE();

            using (ISecurityUoW uow = GetUoWInstance())
            {
                try
                {
                    obj = uow.SecurityRepository.GenPersonCEByUserInfo(usrID);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }

            return obj;
        }
        #endregion
    }
}
