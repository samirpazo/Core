using Microsoft.AspNet.SignalR.Client;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.FrozenProduction.RepositoryInterface.UoW;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;
using System;
using System.Collections.Generic;
using System.Configuration;

namespace SunExpert.FrozenProduction.Service
{
    public partial class FrozenProductionService
    {
        public DataTableAdapter FrzCtnPalletsDiscartLotDetail_P(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FrozenProductionRepository.FrzCtnPalletsDiscartLotDetail_P(dr);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex;
                }
            }
            return list;
        }

        public List<FrzProcessSamplingCE> FrzCtnProcessSamplingJabas_S(FrzProcessSamplingCE obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzCtnProcessSamplingJabas_S(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }

        public int FrzCtnPalletsDiscartLot_I(FrzCtnPalletsDiscartLotCE obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzCtnPalletsDiscartLot_I(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }

        public List<FrzCtnPalletsDiscartLotCE> FrzCtnPalletsDiscartLot_L(FrzCtnPalletsDiscartLotCE obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzCtnPalletsDiscartLot_L(obj);
                }
                catch (Exception ex)
                {
                    Logger.LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }

        public int FrzCtnPalletsDiscartLot_DLT(FrzCtnPalletsDiscartLotCE obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzCtnPalletsDiscartLot_DLT(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }

        public int FrzCtnPalletsDiscartLotDetail_I_VP(FrzCtnPalletsDiscartLotDetailCE obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzCtnPalletsDiscartLotDetail_I_VP(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }

        public int FrzCtnPalletsDiscartLotDetail_I_CORK(FrzCtnPalletsDiscartLotDetailCE obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzCtnPalletsDiscartLotDetail_I_CORK(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }


        public List<FrzCtnPalletsDiscartLotCE> FrzCtnDetailsPaelletsDiscart(FrzCtnPalletsDiscartLotCE obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzCtnDetailsPaelletsDiscart(obj);
                }
                catch (Exception ex)
                {
                    Logger.LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }

        public List<FrzCtnPalletsDiscartLotCE> FrzSavePalletMaturation_Count(FrzCtnPalletsDiscartLotCE obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzSavePalletMaturation_Count(obj);
                }
                catch (Exception ex)
                {
                    Logger.LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }

        public int FrzCtnPalletsDiscartLot_U(FrzCtnPalletsDiscartLotDetailCE obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzCtnPalletsDiscartLot_U(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }

        public int FrzCtnPalletsDiscartLotDetail_U(FrzCtnPalletsDiscartLotDetailCE obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzCtnPalletsDiscartLotDetail_U(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }

        /*public int FrzCtnPalletsDiscartLotDetailPrintQR_S(FrzCtnPalletsDiscartLotDetailCE obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzCtnPalletsDiscartLotDetailPrintQR_S(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }*/


        public List<FrzCtnPalletsDiscartLotDetailCE> FrzCtnPalletsDiscartLotDetailPrintQR_S(FrzCtnPalletsDiscartLotDetailCE obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzCtnPalletsDiscartLotDetailPrintQR_S(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex;
                }
            }
        }


        public List<FrzCtnPalletsDiscartLotDetailCE> FrzCtnPalletsDiscartLotDetailSend_S(FrzCtnPalletsDiscartLotDetailCE obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {

                try
                {

                    return uow.FrozenProductionRepository.FrzCtnPalletsDiscartLotDetailSend_S(obj);

                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }


        public FrzLotProductionSelectionPalletSend FrzLotProductionSelectionPallet_Send_Conditioned(FrzLotProductionSelectionPalletSend obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {

                try
                {
                    FrzLotProductionSelectionPalletSend resul = new FrzLotProductionSelectionPalletSend();
                    resul = uow.FrozenProductionRepository.FrzLotProductionSelectionPallet_Send_Conditioned(obj);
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





    }
}
