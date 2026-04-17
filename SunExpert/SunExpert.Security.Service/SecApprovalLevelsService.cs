using System;
using System.Collections.Generic;
using SunExpert.Helper.Plugin;
using SunExpert.Security.Domain;
using SunExpert.Security.RepositoryInterface;

namespace SunExpert.Security.Service
{
    public partial class SecurityService
    {
        public DataTableAdapter SecApprovalLevelsByPagination(DataTableRequest dt)
        {
            DataTableAdapter dta = new DataTableAdapter();

            using (ISecurityUoW uow = GetUoWInstance())
            {
                try
                {
                    dta = uow.SecurityRepository.SecApprovalLevelsByPagination(dt);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return dta;
        }
        public List<SecApprovalLevelsCE> SecApprovalLevelsByDocument(SecApprovalTransactionCE dt)
        {

            using (ISecurityUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.SecurityRepository.SecApprovalLevelsByDocument(dt);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }
        public SecApprovalLevels SecApprovalLevelsInsert(SecApprovalLevels alv, int usrCreate)
        {
            alv.UsrCreateID = usrCreate;

            using (ISecurityUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.Add<SecApprovalLevels>(alv);
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }

            return alv;
        }
        public SecApprovalLevels SecApprovalLevelsUpdate(SecApprovalLevels alv, int usrUpdate)
        {
            alv.UsrUpdateID = usrUpdate;

            using (ISecurityUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.Attach<SecApprovalLevels>(alv);
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }

            return alv;
        }

    }
}
