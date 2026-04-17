using System;
using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.RepositoryInterface.UoW;

namespace SunExpert.FrozenProduction.Service
{
    public partial class FrozenProductionService
    {
        public List<FrzCtnResponsibleStopDetailCE> FrzCtnResponsibleStopDetail_P(FrzCtnResponsibleStopDetailCE obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzCtnResponsibleStopDetail_P(obj);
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
