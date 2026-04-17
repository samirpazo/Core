using SunExpert.Helper.Plugin;
using SunExpert.Logger;
using SunExpert.Sale.Domain.Entity;
using SunExpert.Sale.RepositoryInterface.UoW;
using System;

namespace SunExpert.Sale.Service
{
    public partial class SaleService
    {

        public SleStatement SleStatement_S(SleStatement obj)
        {
            using (ISaleUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.SttID != 0)
                    {
                        uow.SaleRepository.Attach<SleStatement>(obj);
                    }
                    else
                    {
                        uow.SaleRepository.Add<SleStatement>(obj);
                    }
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
            return obj;
        }

        public DataTableAdapter SleStatement_P(DataTableRequest dt)
        {
            DataTableAdapter list = new DataTableAdapter();
            using (ISaleUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.SaleRepository.SleStatement_P(dt);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw;
                }
            }

            return list;
        }
    }
}
