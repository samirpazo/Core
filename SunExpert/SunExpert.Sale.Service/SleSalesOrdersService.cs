using SunExpert.Logger;
using SunExpert.Sale.Domain.Customize;
using SunExpert.Sale.Domain.Entity;
using SunExpert.Sale.Domain.Filter;
using SunExpert.Sale.RepositoryInterface.UoW;
using System;
using System.Collections.Generic;

namespace SunExpert.Sale.Service
{
    //internal class SleSalesOrdersService
    public partial class SaleService
    {
        public SleSalesOrders SleSalesOrders_S(SleSalesOrders obj)
        {
            using (ISaleUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.SosID != 0)
                    {
                        uow.SaleRepository.Attach<SleSalesOrders>(obj);
                    }
                    else
                    {
                        uow.SaleRepository.Add<SleSalesOrders>(obj);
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

        public List<SleSalesOrdersCE> SleSalesOrders_L(SleSalesOrdersFilter obj)
        {
            using (ISaleUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.SaleRepository.SleSalesOrders_L(obj);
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
