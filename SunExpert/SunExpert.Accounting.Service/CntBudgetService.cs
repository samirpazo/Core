using SunExpert.Accounting.Domain.Customize;
using SunExpert.Accounting.Domain.Entity;
using SunExpert.Accounting.RepositoryInterface.UoW;
using SunExpert.Framework.Enum;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;
using System;
using System.Collections.Generic;

namespace SunExpert.Accounting.Service
{
    public partial class AccountingService
    {
        public DataTableAdapter CntBudget_P(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (IAccountingUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.AccountingRepository.CntBudget_P(dr);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }

        public int CreateBudget(CntBudget bget, int usrCreate)
        {
            bget.UsrCreateID = usrCreate;
            bget.UsrUpdateID = usrCreate;
            //bget.SecStatus = 1;

            if (bget.BudgetDetail != null)
            {
                // bget.BudgetDetail.First().UsrCreateID = usrCreate;
                // bget.BudgetDetail.First().UsrUpdateID = usrCreate;
                // bget.BudgetDetail.First().SecStatus = 1;

            }

            using (IAccountingUoW uow = GetUoWInstance())
            {
                try
                {
                    if (bget.BgtID == 0)
                    {
                        uow.Add<CntBudget>(bget);
                    }
                    else
                    {
                        ManageBudgetDetail(uow, bget.BudgetDetail);
                        uow.Attach<CntBudget>(bget);
                    }
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }

            return bget.BgtID;
        }
        private void ManageBudgetDetail(IAccountingUoW uow, IEnumerable<CntbudgetDetail> bankAccounts)
        {
            foreach (var account in bankAccounts)
            {
                var state = account.BgdID == 0 ? EFEntityState.Added : EFEntityState.Modified;
                uow.ChangeState(account, state);
            }
        }
        public int CntBudget_SaveDetail(CntbudgetDetail obj, int usrCreate)
        {
            obj.UsrCreateID = usrCreate;
            obj.UsrUpdateID = usrCreate;

            using (IAccountingUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.BgdID != 0)
                    {
                        uow.AccountingRepository.Attach<CntbudgetDetail>(obj);
                    }
                    else
                    {
                        uow.AccountingRepository.Add<CntbudgetDetail>(obj);
                    }
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex.GetBaseException();
                }

                return obj.BgdID;
            }
        }
        public int CntBudget_S(CntBudget obj, int usrCreate)
        {
            obj.UsrCreateID = usrCreate;
            obj.UsrUpdateID = usrCreate;

            using (IAccountingUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.BgtID != 0)
                    {
                        uow.AccountingRepository.Attach<CntBudget>(obj);
                    }
                    else
                    {
                        uow.AccountingRepository.Add<CntBudget>(obj);
                    }
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex.GetBaseException();
                }

                return obj.BgtID;
            }
        }
        public List<CntBudgetDetailCE> CntBudgetDetail_L(CntBudgetDetailCE dr)
        {

            List<CntBudgetDetailCE> list = new List<CntBudgetDetailCE>();
            using (IAccountingUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.AccountingRepository.CntBudgetDetail_L(dr);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }
    }
}
