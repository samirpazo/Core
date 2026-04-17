using System;
using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.FrozenProduction.RepositoryInterface.UoW;

namespace SunExpert.FrozenProduction.Service
{
    public partial class FrozenProductionService
    {
        public List<FrzChamberIncomePalletCE> getTunnelChamber(FrzChamberIncomePalletCE obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.getTunnelChamber(obj);
                }
                catch (Exception ex)
                {
                    Logger.LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }

        public FrzChamberIncomePallet FrzChamberIncomePallet_save(FrzChamberIncomePallet obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.CipID != 0)
                    {
                        uow.FrozenProductionRepository.Attach<FrzChamberIncomePallet>(obj);
                    }
                    else
                    {
                        uow.FrozenProductionRepository.Add<FrzChamberIncomePallet>(obj);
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

        public List<FrzChamberIncomePalletCE> getPalletBygroupID(FrzChamberIncomePalletCE obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.getPalletBygroupID(obj);
                }
                catch (Exception ex)
                {
                    Logger.LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }

        public FrzChamberIncomePalletCE getDataPallet(FrzChamberIncomePalletCE obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.getDataPallet(obj);
                }
                catch (Exception ex)
                {
                    Logger.LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }

        public List<FrzChamberIncomePallet> FrzChamberIncomePallet_saveOld(List<FrzChamberIncomePallet> objs)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    foreach (var obj in objs)
                    {
                        if (obj.CipID != 0)
                        {
                            uow.FrozenProductionRepository.Attach<FrzChamberIncomePallet>(obj);
                        }
                        else
                        {
                            uow.FrozenProductionRepository.Add<FrzChamberIncomePallet>(obj);
                        }
                    }
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    Logger.LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
                return objs;
            }
        }
    }
}
