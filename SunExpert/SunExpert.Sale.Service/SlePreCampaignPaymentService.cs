using SunExpert.Helper.Plugin;
using SunExpert.Logger;
using SunExpert.Sale.Domain.Entity;
using SunExpert.Sale.RepositoryInterface.UoW;
using System;

namespace SunExpert.Sale.Service
{
    public partial class SaleService
    {
        public DataTableAdapter SlePreCampaignPayment_P(DataTableRequest dtr)
        {
            DataTableAdapter dta = new DataTableAdapter();
            using (ISaleUoW uow = GetUoWInstance())
            {
                try
                {
                    dta = uow.SaleRepository.SlePreCampaignPayment_P(dtr);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
            return dta;
        }


        public SlePreCampaignPayment SlePreCampaignPayment_S(SlePreCampaignPayment obj)
        {
            using (ISaleUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.PcpID != 0)
                    {
                        uow.SaleRepository.Attach<SlePreCampaignPayment>(obj);
                    }
                    else
                    {
                        uow.SaleRepository.Add<SlePreCampaignPayment>(obj);
                    }
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw;
                }
            }

            return obj;
        }
    }
}
