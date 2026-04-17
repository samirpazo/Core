
using System;
using System.Collections.Generic;
using System.Configuration;
using Microsoft.AspNet.SignalR.Client;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.FrozenProduction.Domain.Filter;
using SunExpert.FrozenProduction.RepositoryInterface.UoW;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;

namespace SunExpert.FrozenProduction.Service
{
    public partial class FrozenProductionService
    {
        public FrzLotProductionSelectionPalletSend FrzLotProductionSelectionPallet_Send(FrzLotProductionSelectionPalletSend obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {

                try
                {
                    FrzLotProductionSelectionPalletSend resul = new FrzLotProductionSelectionPalletSend();
                    resul = uow.FrozenProductionRepository.FrzLotProductionSelectionPallet_Send(obj);
                    return resul;

                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
                finally
                {
                    var connection = new HubConnection(ConfigurationManager.AppSettings["ROOT_API"]);
                    var hub = connection.CreateHubProxy("notification");
                    connection.Start().Wait();
                    hub.Invoke("SendFrozenParihuela",
                        "frozenUpdateWaitingSendParihuela"
                        );
                }
            }
        }


        public FrzLotProductionSelectionPalletSend FrzLotProductionSelectionPallet_U(FrzLotProductionSelectionPalletSend obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {

                try
                {
                    FrzLotProductionSelectionPalletSend resul = new FrzLotProductionSelectionPalletSend();
                    resul = uow.FrozenProductionRepository.FrzLotProductionSelectionPallet_U(obj);
                    return resul;

                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }


        public DataTableAdapter FrzLotProductionSelectionPalletSend_PrintQR(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FrozenProductionRepository.FrzLotProductionSelectionPalletSend_PrintQR(dr);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex;
                }
            }
            return list;
        }

        public List<FrzLotProductionSelectionPalletSendPrintQrCE> FrzLotProductionSelectionPalletSend_List(FrzLotProductionSelectionPalletSendFilter obj)
        {
            List<FrzLotProductionSelectionPalletSendPrintQrCE> list = new List<FrzLotProductionSelectionPalletSendPrintQrCE>();
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FrozenProductionRepository.FrzLotProductionSelectionPalletSend_List(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex;
                }
            }
            return list;
        }

        public List<FrzLotProductionSelectionPalletSendDetailPrintQRCE> FrzLotProductionSelectionPalletSendDetail_PrintQR(int LlpID)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzLotProductionSelectionPalletSendDetail_PrintQR(LlpID);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex;
                }
            }
        }


        public List<LotProductionSelectPalletDetails_PrintQRCE> FrzLotProductionSelectionPalletDetails_PrintQR(int LlpID)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzLotProductionSelectionPalletDetails_PrintQR(LlpID);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex;
                }
            }
        }


        public List<FrzLotProductionSelectionPalletSendCE> FrzLotProductionSelectionPalletSend_S(FrzLotProductionSelectionPalletSend_SFilter obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {

                try
                {

                    return uow.FrozenProductionRepository.FrzLotProductionSelectionPalletSend_S(obj);

                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }


        public FrzLotProductionSelectionPalletSendCE FrzLotProductionSelectionPalletSend_SearchByLlpID(int LlpID)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzLotProductionSelectionPalletSend_SearchByLlpID(LlpID);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }


        #region  Lot Production Calibrated - transferir Pallet
        public FrzLotProductionSelectionPalletTransfer PrfLotProdSelectionPalletTransfer_I(FrzLotProductionSelectionPalletTransfer obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {

                try
                {
                    FrzLotProductionSelectionPalletTransfer resul = new FrzLotProductionSelectionPalletTransfer();
                    resul = uow.FrozenProductionRepository.PrfLotProdSelectionPalletTransfer_I(obj);
                    return resul;

                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }
        #endregion


        #region Lot Production selection - List Cantidad de Kilos por Lote Calibrado
        public List<FrzLotProdSelectionKGCE> FrzLotProdSelectionKG_L(FrzLotProdSelectionFilter obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzLotProdSelectionKG_L(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion

        #region Lot Production selection - List Cantidad de Kilos por Lote Calibrado - mermas
        public List<FrzLotProdSelectionKGCE> FrzLotProdSelectionDecreaseKG_L(FrzLotProdSelectionFilter obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzLotProdSelectionDecreaseKG_L(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion

        #region Lot Production Supply - Pagination

        public DataTableAdapter FrzLotProdSelection_P(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FrozenProductionRepository.FrzLotProdSelection_P(dr);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex;
                }
            }
            return list;
        }

        #endregion



        #region Lista de pallets creados a partir de particiones o uniones
        public List<FrzLotProductionSelectionPalletSendCE> FrzLotProductionSelectionPalletSend_ListPalletPartJoin()
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzLotProductionSelectionPalletSend_ListPalletPartJoin();
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion


        #region Seguimiento de donde vino el pallet
        public List<FrzLotProductionSelectionPalletSendCE> FrzLotProductionSelectionPalletSend_TrackingInformation(int LlpID)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzLotProductionSelectionPalletSend_TrackingInformation(LlpID);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion


        #region Buscar pallet donde esta el pallet en ambiente, tunel, camara o californiano
        public FrzLotProductionSelectionPalletSendCE FrzLotProductionSelectionPalletSend_FindLocation(int LlpID)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzLotProductionSelectionPalletSend_FindLocation(LlpID);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion


        #region Cancelar ingresos a camaras
        public void FrzLotProductionSelectionPalletSend_CancelMaturation(FrzLotProductionSelectionPalletSendFilter obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.FrozenProductionRepository.FrzLotProductionSelectionPalletSend_CancelMaturation(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion
        public List<FrzLotProductionSelectionPalletSendCE> FrzLotProductionSelectionPalletSend_Getweighttypeselection(FrzLotProductionSelectionPalletSend_SFilter obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzLotProductionSelectionPalletSend_Getweighttypeselection(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        public List<FrzLotProductionSelectionPalletSendCE> FrzLotProductionSelectionPalletSend_Getstateproccess(FrzLotProductionSelectionPalletSend_SFilter obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzLotProductionSelectionPalletSend_Getstateproccess(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        public List<FrzLotProductionSelectionPalletSendCE> FrzLotProductionSelectionPalletSend_GetweightSiseFruit(FrzLotProductionSelectionPalletSend_SFilter obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzLotProductionSelectionPalletSend_GetweightSiseFruit(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        public List<FrzLotProductionSelectionPalletSendCE> FrzLotProductionSelectionPalletSend_GetweightVariaty(FrzLotProductionSelectionPalletSend_SFilter obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzLotProductionSelectionPalletSend_GetweightVariaty(obj);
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
