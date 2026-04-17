using SunExpert.Helper.Plugin;
using SunExpert.Logger;
using SunExpert.Sale.Domain.Entity;
using SunExpert.Sale.RepositoryInterface.UoW;
using System;

namespace SunExpert.Sale.Service
{
    public partial class SaleService
    {

        public SleBilling SleBilling_S(SleBilling obj)
        {
            using (ISaleUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.BilID != 0)
                    {
                        uow.SaleRepository.Attach<SleBilling>(obj);
                    }
                    else
                    {
                        uow.SaleRepository.Add<SleBilling>(obj);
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

        public DataTableAdapter SleBilling_P(DataTableRequest dt)
        {
            DataTableAdapter list = new DataTableAdapter();
            using (ISaleUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.SaleRepository.SleBilling_P(dt);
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
