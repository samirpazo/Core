using SunExpert.Helper.Plugin;
using SunExpert.Logger;
using SunExpert.Sale.Domain.Customize;
using SunExpert.Sale.RepositoryInterface.UoW;
using System;

namespace SunExpert.Sale.Service
{
    public partial class SaleService
    {

        public DataTableAdapter SlePackingBoat_P(DataTableRequest dt)
        {
            DataTableAdapter list = new DataTableAdapter();
            using (ISaleUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.SaleRepository.SlePackingBoat_P(dt);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }

            return list;
        }


        public SleDaysWeekCE SleDaysWeek_P(int Week)
        {
            SleDaysWeekCE dta = new SleDaysWeekCE();
            using (ISaleUoW uow = GetUoWInstance())
            {
                try
                {
                    dta = uow.SaleRepository.SleDaysWeek_P(Week);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }

            return dta;
        }

    }
}
