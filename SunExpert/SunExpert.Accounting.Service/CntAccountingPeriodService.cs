using SunExpert.Accounting.Domain.Customize;
using SunExpert.Accounting.Domain.Entity;
using SunExpert.Accounting.RepositoryInterface.UoW;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;
using System;

namespace SunExpert.Accounting.Service
{
    public partial class AccountingService
    {
        public DataTableAdapter CntAccountingPeriod_P(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (IAccountingUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.AccountingRepository.CntAccountingPeriod_P(dr);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }

        public CntAccountingPeriodResponseCE CntAccountingPeriod_Save(CntAccountingPeriod obj)
        {
            using (IAccountingUoW uow = GetUoWInstance())
            {
                try
                {
                    CntAccountingPeriodResponseCE data = uow.AccountingRepository.CntAccountingPeriod_Save(obj);
                    return data;
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
    }
}
