using SunExpert.Helper.Plugin;
using SunExpert.Logger;
using SunExpert.Sale.Domain.Entity;
using SunExpert.Sale.RepositoryInterface.UoW;
using System;

namespace SunExpert.Sale.Service
{
    public partial class SaleService
    {
        public DataTableAdapter ConfigurationCost_P(DataTableRequest dtr)
        {
            try
            {
                DataTableAdapter da = new DataTableAdapter();
                using (ISaleUoW uow = GetUoWInstance())
                {
                    da = uow.SaleRepository.ConfigurationCost_P(dtr);
                }
                return da;
            }
            catch (Exception ex)
            {
                LogHelper.Log(LogTarget.File, ex);
                throw ex.GetBaseException();
            }
        }
        public SleConfigurationCost ConfigurationCost_S(SleConfigurationCost obj)
        {
            SleConfigurationCost cost = new SleConfigurationCost();
            using (ISaleUoW uow = GetUoWInstance())
            {
                if (obj.CfcID != 0)
                {
                    uow.SaleRepository.Attach<SleConfigurationCost>(obj);
                }
                else
                {
                    uow.SaleRepository.Add<SleConfigurationCost>(obj);
                }
                uow.SaveChangesTransaction();
            }
            return cost;
        }
    }
}
