using System;
using SunExpert.Helper.Plugin;
using SunExpert.Security.Domain;
using SunExpert.Security.RepositoryInterface;

namespace SunExpert.Security.Service
{
    public partial class SecurityService
    {
        public DataTableAdapter SecApprovalCircuitByPagination(DataTableRequest dt)
        {
            DataTableAdapter dta = new DataTableAdapter();

            using (ISecurityUoW uow = GetUoWInstance())
            {
                try
                {
                    dta = uow.SecurityRepository.SecApprovalCircuitByPagination(dt);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return dta;
        }
        public DataTableAdapter SecApprovalCircuitByPosition_P(DataTableRequest dt)
        {
            DataTableAdapter dta = new DataTableAdapter();

            using (ISecurityUoW uow = GetUoWInstance())
            {
                try
                {
                    dta = uow.SecurityRepository.SecApprovalCircuitByPosition_P(dt);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return dta;
        }
        public SecApprovalCircuit SecApprovalCircuitInsert(SecApprovalCircuit acc, int usrCreate)
        {
            acc.UsrCreateID = usrCreate;

            using (ISecurityUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.Add<SecApprovalCircuit>(acc);
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }

            return acc;
        }
        public SecApprovalCircuit SecApprovalCircuitUpdate(SecApprovalCircuit acc, int usrUpdate)
        {
            acc.UsrUpdateID = usrUpdate;

            using (ISecurityUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.Attach<SecApprovalCircuit>(acc);
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }

            return acc;
        }
        public DataTableAdapter SecApprovalCircuitCE_S(DataTableRequest dr)
        {
            using (ISecurityUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.SecurityRepository.SecApprovalCircuitCE_S(dr);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }

    }
}
