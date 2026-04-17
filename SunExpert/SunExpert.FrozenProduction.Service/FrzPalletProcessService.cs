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

        #region Agregar un pallet a proceso
        public FrzPalletProcess FrzPalletProcess_Save(FrzPalletProcess obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.PprID != 0)
                    {
                        uow.FrozenProductionRepository.Attach<FrzPalletProcess>(obj);
                    }
                    else
                    {
                        uow.FrozenProductionRepository.Add<FrzPalletProcess>(obj);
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


        #region Listar pallets listos para pasar a desinfección
        public List<FrzPalletProcessCE> FrzPalletProcess_L(FrzPalletProcessFilterCE filter)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzPalletProcess_L(filter);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion


        public DataTableAdapter FrzPalletProcess_P(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FrozenProductionRepository.FrzPalletProcess_P(dr);
                    // 
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
            return list;
        }


        public List<FrzLotProductionSelectionPalletSendCE> FrzPalletProcess_PrintQR(FrzPalletProcessCE obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzPalletProcess_PrintQR(obj);
                    // 
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }


        #region Obtener información del pallet procesado por ID
        public FrzPalletProcessCE FrzPalletProcess_Search(FrzPalletProcessCE obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzPalletProcess_Search(obj);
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
