using System;
using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.FrozenProduction.Domain.Filter;
using SunExpert.FrozenProduction.RepositoryInterface.UoW;
using SunExpert.Logger;

namespace SunExpert.FrozenProduction.Service
{
    public partial class FrozenProductionService
    {

        #region Agregar una particion de un pallet dentro del tunnel
        public FrzMatureBalancePallet FrzMatureBalancePallet_Save(FrzMatureBalancePallet obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.MbpID != 0)
                    {
                        uow.FrozenProductionRepository.Attach<FrzMatureBalancePallet>(obj);
                    }
                    else
                    {
                        uow.FrozenProductionRepository.Add<FrzMatureBalancePallet>(obj);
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
        #endregion


        #region Listar pallets que han sido particionados y pueden ser unidos
        public List<FrzLotProductionSelectionPalletSendCE> FrzLotProductionSelectionPalletSend_ListPartition(int LlpID)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzLotProductionSelectionPalletSend_ListPartition(LlpID);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion


        #region Unir pallets en un solo
        public void FrzMatureBalancePallet_JoinPalletsTunnel(FrzMatureBalancePalletFilter obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.FrozenProductionRepository.FrzMatureBalancePallet_JoinPalletsTunnel(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion

    }
}
