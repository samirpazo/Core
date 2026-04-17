using SunExpert.Helper.Plugin;
using SunExpert.Logger;
using SunExpert.Sale.Domain;
using SunExpert.Sale.RepositoryInterface.UoW;
using System;

namespace SunExpert.Sale.Service
{
    public partial class SaleService
    {
        public DataTableAdapter SleProjectionWeekDetail_P(DataTableRequest dtr)
        {
            try
            {
                DataTableAdapter da = new DataTableAdapter();
                using (ISaleUoW uow = GetUoWInstance())
                {
                    da = uow.SaleRepository.SleProjectionWeekDetail_P(dtr);
                }
                return da;
            }
            catch (Exception ex)
            {
                LogHelper.Log(LogTarget.File, ex);
                throw ex.GetBaseException();
            }
        }
        public SleProjectionWeekDetail SleProjectionWeekDetail_Save(SleProjectionWeekDetail obj)
        {
            SleProjectionWeekDetail cost = new SleProjectionWeekDetail();
            using (ISaleUoW uow = GetUoWInstance())
            {
                if (obj.SpwID != 0)
                {
                    uow.SaleRepository.Attach<SleProjectionWeekDetail>(obj);
                }
                else
                {
                    uow.SaleRepository.Add<SleProjectionWeekDetail>(obj);
                }
                uow.SaveChangesTransaction();
            }
            return cost;
        }
    }
}
