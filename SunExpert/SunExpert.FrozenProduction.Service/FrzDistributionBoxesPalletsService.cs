using System;
using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.RepositoryInterface.UoW;
using SunExpert.Logger;

namespace SunExpert.FrozenProduction.Service
{
    public partial class FrozenProductionService
    {
        public FrzDistributionBoxesPalletsCE FrzDistributionBoxesPallets_I(FrzDistributionBoxesPalletsCE obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzDistributionBoxesPallets_I(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }

        public List<FrzDistributionBoxesPalletsCE> FrzDistributionBoxesPallets_L(FrzDistributionBoxesPalletsCE obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzDistributionBoxesPallets_L(obj);
                }
                catch (Exception ex)
                {
                    Logger.LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }
        public FrzDistributionBoxesPalletsCE FrzDistributionBoxesPallets_U(FrzDistributionBoxesPalletsCE obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzDistributionBoxesPallets_U(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        public int FrzDistributionBoxesPallets_RDST(FrzDistributionBoxesPalletsCE obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    foreach (var item in obj.List)
                    {
                        uow.FrozenProductionRepository.FrzDistributionBoxesPallets_RDST(item, obj.CipIDOrigin.Value, obj.CountOfDivide.Value, obj.NumberBoxes.Value, obj.WeightNetBoxes.Value, obj.UsrUpdateID.Value, obj.UsrCreateID.Value);

                    }

                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
                return 0;
            }
        }
        public int FrzDistributionBoxesPallets_EndProcess(FrzDistributionBoxesPalletsCE obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    foreach (var item in obj.ListEndProcess)
                    {
                        uow.FrozenProductionRepository.FrzDistributionBoxesPallets_EndProcess(item, obj.UsrUpdateID.Value);

                    }

                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
                return 0;
            }
        }







    }
}
