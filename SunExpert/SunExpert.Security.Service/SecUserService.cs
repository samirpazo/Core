using System;
using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Encrypt;
using SunExpert.Helper.Plugin;
using SunExpert.Security.Domain;
using SunExpert.Security.RepositoryInterface;

namespace SunExpert.Security.Service
{
    public partial class SecurityService
    {
        #region SecUser
        public DataTableAdapter SecUsersByPagination(DataTableRequest dt)
        {
            DataTableAdapter dta = new DataTableAdapter();

            using (ISecurityUoW uow = GetUoWInstance())
            {
                try
                {
                    dta = uow.SecurityRepository.SecUsersByPagination(dt);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return dta;
        }
        public SecUser SecUserInsert(SecUser usr, int usrCreate)
        {
            usr.UsrCreateID = usrCreate;

            if (usr.UsrPassword != null && usr.UsrPassword.Length == 0)
                usr.UsrPassword = Encrypter.Encrypt(usr.UsrName.ToLower());
            else
                usr.UsrPassword = Encrypter.Encrypt(usr.UsrPassword);

            using (ISecurityUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.Add<SecUser>(usr);
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }

            return usr;
        }
        public SecUser SecUserUpdate(SecUser usr, int usrUpdate)
        {
            usr.UsrUpdateID = usrUpdate;
            if (usr.UsrPassword != null && usr.UsrPassword.Length > 0)
                usr.UsrPassword = Encrypter.Encrypt(usr.UsrPassword);

            using (ISecurityUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.Attach<SecUser>(usr);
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

        #region SecUserOption
        public SecUserOptionCE SecUserOption(int usrID, int optID)
        {
            SecUserOptionCE uso;

            using (ISecurityUoW uow = GetUoWInstance())
            {
                try
                {
                    uso = uow.SecurityRepository.SecUserOption(usrID, optID);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return uso;
        }
        public List<SecUserOption> SecUserOptions(int usrID)
        {
            List<SecUserOption> uso;

            using (ISecurityUoW uow = GetUoWInstance())
            {
                try
                {
                    uso = uow.SecurityRepository.SecUserOptionsByUser(usrID);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return uso;
        }
        public List<SecUserOption> SecUserOptionSave(List<SecUserOption> obj, int usrCreate)
        {
            obj.All(uso =>
            {
                uso.UsrCreateID = usrCreate;
                uso.UsrUpdateID = usrCreate;

                if (uso.SecUserOptionArea != null)
                    uso.SecUserOptionArea.All(x => { x.UsoID = uso.UsoID; x.UsrCreateID = usrCreate; x.UsrUpdateID = usrCreate; return true; });

                if (uso.SecUserOptionLevel != null)
                    uso.SecUserOptionLevel.All(x => { x.UsoID = uso.UsoID; x.UsrCreateID = usrCreate; x.UsrUpdateID = usrCreate; return true; });

                if (uso.SecUserOptionPayroll != null)
                    uso.SecUserOptionPayroll.All(x => { x.UsoID = uso.UsoID; x.UsrCreateID = usrCreate; x.UsrUpdateID = usrCreate; return true; });

                if (uso.SecUserOptionSpecialPermission != null)
                    uso.SecUserOptionSpecialPermission.All(x => { x.UsoID = uso.UsoID; x.UsrCreateID = usrCreate; x.UsrUpdateID = usrCreate; return true; });

                if (uso.SecUserOptionTransaction != null)
                    uso.SecUserOptionTransaction.All(x => { x.UsoID = uso.UsoID; x.UsrCreateID = usrCreate; x.UsrUpdateID = usrCreate; return true; });
                return true;
            });
            using (ISecurityUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.Attach<SecUserOption>(obj);

                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }

            return obj;
        }
        public void SecUserOptionCopy(int usrID, List<SecUserCE> usrs, int usrUpdate)
        {
            string users = "";

            usrs.All(x =>
            {
                users = x.UsrID + ",";
                return true;
            });

            using (ISecurityUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.SecurityRepository.SecUserOptionCopy(usrID, users, usrUpdate);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }

        }


        public void SecUser_SaveSignature(SecUser Usr)
        {
            using (ISecurityUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.SecurityRepository.SecUser_SaveSignature(Usr);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }

        }


        #endregion
    }
}
