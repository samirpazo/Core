using System;
using SunExpert.Helper.Plugin;
using SunExpert.Security.Domain.Entity;
using SunExpert.Security.RepositoryInterface;

namespace SunExpert.Security.Service
{
    //internal class SecDesktopNotificationService
    public partial class SecurityService
    {

        public DataTableAdapter HmnAgreementCritical_P(DataTableRequest dt)
        {
            DataTableAdapter obj = null;

            using (ISecurityUoW uow = GetUoWInstance())
            {
                try
                {
                    obj = uow.SecurityRepository.HmnAgreementCritical_P(dt);
                }
                catch (Exception ex)
                {

                }
            }

            return obj;
        }
        public HmnAgreementCriticality HmnAgreementCritical_I(HmnAgreementCriticality crt)
        {

            using (ISecurityUoW uow = GetUoWInstance())
            {
                try
                {
                    if (crt.AcyID == 0)
                    {
                        uow.SecurityRepository.Add(crt);
                    }
                    else
                    {
                        uow.SecurityRepository.Attach(crt);
                    }

                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {

                }
            }

            return crt;
        }
    }
}
