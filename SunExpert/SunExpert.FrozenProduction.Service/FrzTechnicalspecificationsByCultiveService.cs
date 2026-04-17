using System;
using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.FrozenProduction.RepositoryInterface.UoW;
using SunExpert.Logger;

namespace SunExpert.FrozenProduction.Service
{
    public partial class FrozenProductionService
    {

        public FrzTechnicalspecificationsByCultive FrzTechnicalspecificationsByCultive_Save(FrzTechnicalspecificationsByCultive obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.fsaId != 0)
                    {
                        uow.FrozenProductionRepository.Attach<FrzTechnicalspecificationsByCultive>(obj);
                    }
                    else
                    {
                        uow.FrozenProductionRepository.Add<FrzTechnicalspecificationsByCultive>(obj);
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

        public List<FrzTechnicalspecificationsByCultiveCE> FrzTechnicalspecificationsByCultive_L(FrzTechnicalspecificationsByCultiveCE obj)
        {
            List<FrzTechnicalspecificationsByCultiveCE> list;

            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FrozenProductionRepository.FrzTechnicalspecificationsByCultive_L(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw;
                }

                return list;
            }
        }
    }
}
