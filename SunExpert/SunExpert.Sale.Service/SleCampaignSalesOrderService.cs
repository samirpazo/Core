using SunExpert.Logger;
using SunExpert.Sale.Domain.Customize;
using SunExpert.Sale.Domain.Entity;
using SunExpert.Sale.Domain.Filter;
using SunExpert.Sale.RepositoryInterface.UoW;
using System;
using System.Collections.Generic;

namespace SunExpert.Sale.Service
{
    //internal class SleCampaignSalesOrderService
    public partial class SaleService
    {
        public SleCampaignSalesOrder SleCampaignSalesOrder_S(SleCampaignSalesOrder obj)
        {
            using (ISaleUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.CsoID != 0)
                    {
                        uow.SaleRepository.Attach<SleCampaignSalesOrder>(obj);
                    }
                    else
                    {
                        uow.SaleRepository.Add<SleCampaignSalesOrder>(obj);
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

        public List<SleCampaignSalesOrderCE> SleCampaignSalesOrder_L(SleCampaignSalesOrderFilter obj)
        {
            using (ISaleUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.SaleRepository.SleCampaignSalesOrder_L(obj);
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
