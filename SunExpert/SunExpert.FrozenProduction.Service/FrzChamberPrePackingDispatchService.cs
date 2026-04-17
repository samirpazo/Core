using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.FrozenProduction.RepositoryInterface.UoW;
using SunExpert.Logger;
using System;
using System.Collections.Generic;

namespace SunExpert.FrozenProduction.Service
{
    public partial class FrozenProductionService
    {
        public FrzChamberPrePackingDispatch FrzChamberPrePackingDispatch_Save(FrzChamberPrePackingDispatch obj)
        {

            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.PppID != 0)
                    {
                        uow.FrozenProductionRepository.Attach<FrzChamberPrePackingDispatch>(obj);
                    }
                    else
                    {
                        uow.FrozenProductionRepository.Add<FrzChamberPrePackingDispatch>(obj);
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

        public FrzChamberPrePackingDispatchCE FrzChamberPrePackingDispatch_Get(FrzChamberPrePackingDispatch obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzChamberPrePackingDispatch_Get(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }

        public List<FrzChamberPrePackingDispatchCE> FrzChamberPrePackingDispatch_GetGuide(FrzChamberPrePackingDispatchCE obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzChamberPrePackingDispatch_GetGuide(obj);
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
