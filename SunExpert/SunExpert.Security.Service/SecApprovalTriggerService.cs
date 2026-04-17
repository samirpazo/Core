using System;
using SunExpert.Helper.Plugin;
using SunExpert.Security.Domain;
using SunExpert.Security.RepositoryInterface;

namespace SunExpert.Security.Service
{
    public partial class SecurityService
    {
        public DataTableAdapter SecApprovalTriggerByPagination(DataTableRequest dt)
        {
            DataTableAdapter dta = new DataTableAdapter();

            using (ISecurityUoW uow = GetUoWInstance())
            {
                try
                {
                    dta = uow.SecurityRepository.SecApprovalTriggerByPagination(dt);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return dta;
        }
        public SecApprovalTrigger SecApprovalTriggerInsert(SecApprovalTrigger atg, int usrCreate)
        {
            atg.UsrCreateID = usrCreate;

            using (ISecurityUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.Add<SecApprovalTrigger>(atg);
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }

            return atg;
        }
        public SecApprovalTrigger SecApprovalTriggerUpdate(SecApprovalTrigger atg, int usrUpdate)
        {
            atg.UsrUpdateID = usrUpdate;

            using (ISecurityUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.Attach<SecApprovalTrigger>(atg);
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }

            return atg;
        }

    }
}
