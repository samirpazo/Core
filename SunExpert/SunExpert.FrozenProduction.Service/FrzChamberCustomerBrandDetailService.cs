using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.RepositoryInterface.UoW;
using System;
using System.Collections.Generic;

namespace SunExpert.FrozenProduction.Service
{
    public partial class FrozenProductionService
    {
        public List<FrzChamberCustomerBrandDetailCE> FrzChamberCustomerBrandDetail_P(FrzChamberCustomerBrandDetailCE obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzChamberCustomerBrandDetail_P(obj);
                }
                catch (Exception ex)
                {
                    Logger.LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }
    }
}
