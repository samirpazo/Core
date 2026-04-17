using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.FrozenProduction.RepositoryInterface.UoW;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;
using System;
using System.Collections.Generic;

namespace SunExpert.FrozenProduction.Service
{
    public partial class FrozenProductionService
    {
        public DataTableAdapter FrzChamberDispatchTunnels_P(DataTableRequest dr)
        {
            DataTableAdapter list = new DataTableAdapter();
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FrozenProductionRepository.FrzChamberDispatchTunnels_P(dr);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
            return list;
        }
        public List<FrzChamberDispatchTunnelsCE> FrzChamberDispatchTunnels_L(FrzChamberDispatchTunnels frz)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzChamberDispatchTunnels_L(frz);
                }
                catch (Exception ex)
                {
                    Logger.LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }
        public FrzChamberDispatchTunnelsCE FrzChamberDispatchTunnelsDetail_L(FrzChamberDispatchTunnelsCE obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzChamberDispatchTunnelsDetail_L(obj);
                }
                catch (Exception ex)
                {
                    Logger.LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }
        public FrzChamberDispatchTunnelsCE FrzChamberDispatchTunnelsMoved_I(FrzChamberDispatchTunnelsCE obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzChamberDispatchTunnelsMoved_I(obj);
                }
                catch (Exception ex)
                {
                    Logger.LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }
        public FrzChamberDispatchTunnels FrzChamberDispatchTunnels_Save(FrzChamberDispatchTunnels obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.CdtID != 0)
                    {
                        uow.FrozenProductionRepository.Attach<FrzChamberDispatchTunnels>(obj);
                    }
                    else
                    {
                        uow.FrozenProductionRepository.Add<FrzChamberDispatchTunnels>(obj);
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

        public List<FrzChamberDispatchTunnelsCE> FrzChamberDispatchTunnels_PalletExternal(FrzChamberDispatchTunnelsCE frz)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzChamberDispatchTunnels_PalletExternal(frz);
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
