using System;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.FrozenProduction.RepositoryInterface.UoW;
using SunExpert.Logger;

namespace SunExpert.FrozenProduction.Service
{
    public partial class FrozenProductionService
    {
        public FrzMaturationTunnelPalletReEntry FrzMaturationTunnelPalletReEntry_I(FrzMaturationTunnelPalletReEntry obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.FrozenProductionRepository.FrzMaturationTunnelPalletReEntry_I(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
            return obj;
        }
        public FrzMaturationTunnelPalletReEntry FrzMaturationTunnelPalletReEntry_U(FrzMaturationTunnelPalletReEntry obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.FrozenProductionRepository.FrzMaturationTunnelPalletReEntry_U(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
            return obj;
        }


        public FrzMaturationTunnelPalletReEntry FrzMaturationTunnelPalletReEntry_Entry(FrzMaturationTunnelPalletReEntry obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.FrozenProductionRepository.FrzMaturationTunnelPalletReEntry_Entry(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
            return obj;
        }


    }
}
