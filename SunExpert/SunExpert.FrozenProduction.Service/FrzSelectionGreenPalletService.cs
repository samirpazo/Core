using System;
using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.FrozenProduction.RepositoryInterface.UoW;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;

namespace SunExpert.FrozenProduction.Service
{
    public partial class FrozenProductionService
    {
        public DataTableAdapter FrzSelectionGreenPallet_P(DataTableRequest dr)
        {
            DataTableAdapter list = new DataTableAdapter();
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FrozenProductionRepository.FrzSelectionGreenPallet_P(dr);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }

        public FrzSelectionGreenPallet FrzSelectionGreenPallet_Save(FrzSelectionGreenPallet obj)
        {

            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.FspID != 0)
                    {
                        uow.FrozenProductionRepository.Attach<FrzSelectionGreenPallet>(obj);
                    }
                    else
                    {
                        uow.FrozenProductionRepository.Add<FrzSelectionGreenPallet>(obj);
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

        public List<FrzSelectionGreenPalletCE> FrzSelectionGreenPallet_List(FrzSelectionGreenPalletCE obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzSelectionGreenPallet_List(obj);
                }
                catch (Exception ex)
                {
                    Logger.LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }
        public FrzSelectionGreenPalletCE FrzSelectionGreenPallet_SendPallet(FrzSelectionGreenPallet obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzSelectionGreenPallet_SendPallet(obj);
                }
                catch (Exception ex)
                {
                    Logger.LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }

        public List<FrzLotProductionSelectionPalletSendDetailPrintQRCE> GetDetailQR(int LlpID)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.GetDetailQR(LlpID);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex;
                }
            }
        }

        public List<FrzSelectionGreenPalletSendCE> updateQuantitysJaba(List<FrzSelectionGreenPalletSendCE> objs)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                List<FrzSelectionGreenPalletSendCE> list = new List<FrzSelectionGreenPalletSendCE>();
                try
                {
                    foreach (var obj in objs)
                    {
                        list.Add(uow.FrozenProductionRepository.updateQuantitysJaba(obj));
                    }
                    return list;
                }
                catch (Exception ex)
                {
                    LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex;
                }
            }
        }
    }
}
