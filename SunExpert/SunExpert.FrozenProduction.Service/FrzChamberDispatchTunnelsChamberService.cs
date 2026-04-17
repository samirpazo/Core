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
        public FrzChamberDispatchTunnelsChamber FrzChamberDispatchTunnelsChamber_Save(FrzChamberDispatchTunnelsChamber obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.CdtID != 0)
                    {
                        if (obj.tunnelsDetails != null)
                        {
                            uow.FrozenProductionRepository.Attach<FrzChamberDispatchTunnelsDetails>(obj.tunnelsDetails);
                        }
                        uow.FrozenProductionRepository.Attach<FrzChamberDispatchTunnelsChamber>(obj);
                    }
                    else
                    {
                        uow.FrozenProductionRepository.Add<FrzChamberDispatchTunnelsChamber>(obj);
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

        public List<FrzChamberDispatchTunnelsChamberCE> FrzChamberDispatchTunnelsChamber_List(FrzChamberDispatchTunnelsChamber obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzChamberDispatchTunnelsChamber_List(obj);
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
