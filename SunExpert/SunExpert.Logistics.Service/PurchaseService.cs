using System;
using System.Collections.Generic;
using SunExpert.Logistics.Domain;
using SunExpert.Logistics.Domain.Customize;
using SunExpert.Logistics.RepositoryInterface.UoW;

namespace SunExpert.Logistics.Service
{
    public partial class LogisticsService
    {
        public List<TypePurchaseCE> LgsTypePurchase_L()
        {

            using (ILogisticsUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.LogisticsRepository.LgsTypePurchase_L();
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }
        public List<PurchasingManagerCE> LgsPurchasingManager_L()
        {

            using (ILogisticsUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.LogisticsRepository.LgsPurchasingManager_L();
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }
        public List<OperationClassPurchaseCE> LgsOperationClassPurchase_L()
        {

            using (ILogisticsUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.LogisticsRepository.LgsOperationClassPurchase_L();
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }

        public LgsOrderPurchaseCE Lgs_OrderPurchase_ByID(LgsOrderPurchaseCE dr)
        {
            using (ILogisticsUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.LogisticsRepository.Lgs_OrderPurchase_ByID(dr);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }


    }
}
