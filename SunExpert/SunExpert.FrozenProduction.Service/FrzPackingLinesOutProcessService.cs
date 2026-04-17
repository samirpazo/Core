using System;
using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.FrozenProduction.RepositoryInterface.UoW;

namespace SunExpert.FrozenProduction.Service
{
    public partial class FrozenProductionService
    {
        public FrzPackingLinesOutProcess FrzPackingLinesOutProcess_Save(FrzPackingLinesOutProcess obj)
        {

            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.PlpID != 0)
                    {
                        uow.FrozenProductionRepository.Attach<FrzPackingLinesOutProcess>(obj);
                    }
                    else
                    {
                        uow.FrozenProductionRepository.Add<FrzPackingLinesOutProcess>(obj);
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


        public List<FrzPackingLinesOutProcessCE> FrzPackingLinesOutFree_L(FrzPackingLinesOutProcessCE obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzPackingLinesOutFree_L(obj);
                }
                catch (Exception ex)
                {
                    Logger.LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }


        /*public List<FrzPackingLinesOutProcessCE> FrzPackingLinesOutAll_L(FrzPackingLinesOutProcessCE obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzPackingLinesOutAll_L(obj);
                }
                catch (Exception ex)
                {
                    Logger.LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }*/





    }
}
