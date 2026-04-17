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
        public FrzPackingLinesInProcess FrzPackingLinesInProcess_Save(FrzPackingLinesInProcess obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.PliID != 0)
                    {
                        uow.FrozenProductionRepository.Attach<FrzPackingLinesInProcess>(obj);
                    }
                    else
                    {
                        uow.FrozenProductionRepository.Add<FrzPackingLinesInProcess>(obj);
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

        public List<FrzPackingLinesInProcessCE> FrzPackingLinesInProcess_L(FrzPackingLinesInProcess obj)
        {
            List<FrzPackingLinesInProcessCE> list;
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FrozenProductionRepository.FrzPackingLinesInProcess_L(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
            return list;
        }
    }
}
