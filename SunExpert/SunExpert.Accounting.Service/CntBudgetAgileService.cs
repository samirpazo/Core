using SunExpert.Accounting.Domain.Entity;
using SunExpert.Accounting.RepositoryInterface.UoW;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;
using System;

namespace SunExpert.Accounting.Service
{
    public partial class AccountingService
    {
        public DataTableAdapter CntBudgetAgile_P(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (IAccountingUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.AccountingRepository.CntBudgetAgile_P(dr);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }

        public CntBudgetAgile CntBudgetAgile_S(CntBudgetAgile obj)
        {
            using (IAccountingUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.BgtID != 0)
                    {
                        uow.AccountingRepository.Attach<CntBudgetAgile>(obj);
                    }
                    else
                    {
                        uow.AccountingRepository.Add<CntBudgetAgile>(obj);
                    }
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }

                return obj;
            }
        }
    }
}
