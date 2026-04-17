using System;
using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.FrozenProduction.RepositoryInterface.UoW;

namespace SunExpert.FrozenProduction.Service
{
    public partial class FrozenProductionService
    {
        public FrzPackingWorkStationProcess FrzPackingWorkStationProcess_save(FrzPackingWorkStationProcess obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.PwpID != 0)
                    {
                        uow.FrozenProductionRepository.Attach<FrzPackingWorkStationProcess>(obj);
                    }
                    else
                    {
                        uow.FrozenProductionRepository.Add<FrzPackingWorkStationProcess>(obj);
                    }
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    Logger.LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
                return obj;
            }
        }

        public List<FrzPackingWorkStationProcessCE> FrzPackingWorkStationProcess_L(FrzPackingWorkStationProcess obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzPackingWorkStationProcess_L(obj);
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
