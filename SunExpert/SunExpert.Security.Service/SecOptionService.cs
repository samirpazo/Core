using System;
using System.Collections.Generic;
using System.Linq;
using SunExpert.Security.Domain;
using SunExpert.Security.RepositoryInterface;

namespace SunExpert.Security.Service
{
    public partial class SecurityService
    {
        #region SecOption
        public List<SecOption> SecOptions(byte secStatus)
        {
            List<SecOption> listt;

            using (ISecurityUoW uow = GetUoWInstance())
            {
                try
                {
                    listt = uow.SecurityRepository.SecOptions(secStatus);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return listt;
        }

        public SecOption SecOption(int optID)
        {
            SecOption opt;

            using (ISecurityUoW uow = GetUoWInstance())
            {
                try
                {
                    opt = uow.SecurityRepository.SecOption(optID);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return opt;
        }

        public SecOption SecOptionInsert(SecOption opt, int usrCreate)
        {
            opt.UsrCreateID = usrCreate;

            using (ISecurityUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.Add<SecOption>(opt);
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }

            return opt;
        }
        public SecOption SecOptionUpdate(SecOption opt, int usrUpdate)
        {
            opt.UsrUpdateID = usrUpdate;
            SecOption temp = SecOption(opt.OptID);

            temp.SecOptionLevel.All(x =>
            {
                if (opt.SecOptionLevel.FirstOrDefault(o => o.TypeLevel == x.TypeLevel) == null)
                {
                    x.SecStatus = 0;
                    x.UsrUpdateID = usrUpdate;
                    opt.SecOptionLevel.Add(x);
                }
                return true;
            });

            temp.SecOptionTransaction.All(x =>
            {
                if (opt.SecOptionTransaction.FirstOrDefault(o => o.TypeOperation == x.TypeOperation) == null)
                {
                    x.SecStatus = 0;
                    x.UsrUpdateID = usrUpdate;
                    opt.SecOptionTransaction.Add(x);
                }
                return true;
            });
            temp.SecOptionSpecialPermission.All(x =>
            {
                if (opt.SecOptionSpecialPermission.FirstOrDefault(o => o.OspID == x.OspID) == null)
                {
                    x.SecStatus = 0;
                    x.UsrUpdateID = usrUpdate;
                    opt.SecOptionSpecialPermission.Add(x);
                }
                return true;
            });

            using (ISecurityUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.Attach<SecOption>(opt);
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }

            return opt;
        }
        public List<SecOption> SecOptionUpdate(List<SecOption> list, int usrUpdate)
        {

            list.All(opt => { opt.UsrUpdateID = usrUpdate; return true; });

            using (ISecurityUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.Attach<SecOption>(list);
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }

            return list;
        }
        public List<SecOption> SecOptionsByUserMenu(int usrID, bool showMobile)
        {
            List<SecOption> list = new List<SecOption>();

            using (ISecurityUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.SecurityRepository.SecOptionsByUserMenu(usrID, showMobile);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }
        #endregion
    }
}
