using System;
using System.Collections.Generic;
using SunExpert.Helper.Plugin;
using SunExpert.Security.Domain.Customize;
using SunExpert.Security.Domain.Entity;
using SunExpert.Security.RepositoryInterface;

namespace SunExpert.Security.Service
{
    //internal class SecDesktopNotificationService
    public partial class SecurityService
    {
        public List<SecDesktopNotificationCE> SecDesktopNotificationCE_L(SecDesktopNotificationCE dn)
        {
            List<SecDesktopNotificationCE> obj = null;

            using (ISecurityUoW uow = GetUoWInstance())
            {
                try
                {
                    obj = uow.SecurityRepository.SecDesktopNotificationCE_L(dn);
                }
                catch (Exception ex)
                {

                }
            }

            return obj;
        }
        public DataTableAdapter SecDesktopNotificationByPagination(DataTableRequest dt)
        {
            DataTableAdapter obj = null;

            using (ISecurityUoW uow = GetUoWInstance())
            {
                try
                {
                    obj = uow.SecurityRepository.SecDesktopNotificationByPagination(dt);
                }
                catch (Exception ex)
                {

                }
            }

            return obj;
        }

        public SecDesktopNotification SecDesktopNotificationInsert(SecDesktopNotification usr)
        {

            using (ISecurityUoW uow = GetUoWInstance())
            {
                try
                {
                    if (usr.SdnID == 0)
                    {
                        uow.SecurityRepository.Add(usr);
                    }
                    else
                    {
                        uow.SecurityRepository.Attach(usr);
                    }

                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {

                }
            }

            return usr;
        }
        public SecDesktopNotification SecDesktopNotificationUpdate(SecDesktopNotification obj)
        {


            using (ISecurityUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.SecurityRepository.Attach(obj);
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {

                }
            }

            return obj;
        }

    }
}
