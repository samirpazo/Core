using SunExpert.Helper.Plugin;
using SunExpert.Logger;
using SunExpert.Sale.Domain;
using SunExpert.Sale.RepositoryInterface.UoW;
using System;

namespace SunExpert.Sale.Service
{
    public partial class SaleService
    {
        public DataTableAdapter SleProjectionWeek_P(DataTableRequest dtr)
        {
            try
            {
                DataTableAdapter da = new DataTableAdapter();
                using (ISaleUoW uow = GetUoWInstance())
                {
                    da = uow.SaleRepository.SleProjectionWeek_P(dtr);
                }
                return da;
            }
            catch (Exception ex)
            {
                LogHelper.Log(LogTarget.File, ex);
                throw ex.GetBaseException();
            }
        }
        public SleProjectionWeek SleProjectionWeek_Save(SleProjectionWeek obj)
        {
            SleProjectionWeek cost = new SleProjectionWeek();
            using (ISaleUoW uow = GetUoWInstance())
            {
                if (obj.SpwID != 0)
                {
                    uow.SaleRepository.Attach<SleProjectionWeek>(obj);
                }
                else
                {
                    uow.SaleRepository.Add<SleProjectionWeek>(obj);
                }
                uow.SaveChangesTransaction();
            }
            return cost;
        }

    }
}

