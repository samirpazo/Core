using System;
using SunExpert.Helper.Plugin;
using SunExpert.Security.Domain.Customize;
using SunExpert.Security.RepositoryInterface;

namespace SunExpert.Security.Service
{
    public partial class SecurityService
    {
        public SecTransactionCE SecTransaction_ByAlert(SecAlertCE dt)
        {

            using (ISecurityUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.SecurityRepository.SecTransaction_ByAlert(dt);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }
        public DataTableAdapter SecAlert_P(DataTableRequest dt)
        {
            DataTableAdapter dta = new DataTableAdapter();

            using (ISecurityUoW uow = GetUoWInstance())
            {
                try
                {
                    dta = uow.SecurityRepository.SecAlert_P(dt);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
            return dta;
        }
        public void SecAlert_Check()
        {
            using (ISecurityUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.SecurityRepository.SecAlert_Check();
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }
    }
}
