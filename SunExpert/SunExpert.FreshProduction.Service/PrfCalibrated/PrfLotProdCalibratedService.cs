using Microsoft.AspNet.SignalR.Client;
using Sunexpert.FreshProduction.Domain;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.RepositoryInterface.UoW;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;

namespace SunExpert.FreshProduction.Service
{
    public partial class FreshProductionService
    {
        #region Lot Production Calibrated - Pagination

        public DataTableAdapter PrfLotProdCalibrated_P(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FreshProductionRepository.PrfLotProdCalibrated_P(dr);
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

        #region Lot Production Calibrated - Grabar Armar Pallet

        public PrfLotProdSupplyPallet PrfLotProdSupplyPallet_Save(PrfLotProdSupplyPallet obj)
        {

            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.LppID == 0)
                    {
                        uow.FreshProductionRepository.Add<PrfLotProdSupplyPallet>(obj);
                    }
                    else
                    {
                        uow.FreshProductionRepository.Attach<PrfLotProdSupplyPallet>(obj);
                    }
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex.GetBaseException();
                }


                return obj;
            }

        }
        #endregion

        #region Lot Production Calibrated - Search Pallet
        public List<PrfLotProdSupplyPalletCE> PrfLotProdSupplyPallet_S(PrfLotProdSupplyPalletCE obj)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FreshProductionRepository.PrfLotProdSupplyPallet_S(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }

        #endregion

        #region Lot Production Calibrated - Listar todos los pallet enviados
        public List<PrfLotProdSupplyPalletSendCE> PrfLotProdSupplyPalletSend_S(PrfLotProdCalibratedFilter obj)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FreshProductionRepository.PrfLotProdSupplyPalletSend_S(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }

        #endregion


        #region Lot Production Calibrated - Listar todos los pallet enviados fsma
        public List<PrfLotProdSupplyPalletSendCE> PrfLotProdSupplyPalletSendM_S(PrfLotProdCalibratedFilter obj)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FreshProductionRepository.PrfLotProdSupplyPalletSendM_S(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }

        #endregion

        #region Lot Production Calibrated - Definicion Pallet
        public List<PrfLotProdSupplyPalletCE> PrfLotProdSupplyPalletDed_S(int PrsID, byte TypeCrop)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FreshProductionRepository.PrfLotProdSupplyPalletDed_S(PrsID, TypeCrop);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }

        #endregion

        #region Lot Production Calibrated - Paginated para Imprimir QR

        public DataTableAdapter PrfLotProdCalibratedPrintQR_P(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FreshProductionRepository.PrfLotProdCalibratedPrintQR_P(dr);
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

        #region Lot Production Calibrated - Buscar Detalle de Parihuela para imprimir QR
        public List<PrfLotProdSupplyPrintDetailQRCE> PrfLotProdCalibratedDetailPrintQR_S(int LlpID)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FreshProductionRepository.PrfLotProdCalibratedDetailPrintQR_S(LlpID);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }

        #endregion


        #region  Lot Production Calibrated -enviar Pallet
        public PrfLotProdSupplyPalletSendCE PrfLotProdSupplyPallet_Send(PrfLotProdSupplyPalletArmedCE obj)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {

                try
                {
                    PrfLotProdSupplyPalletSendCE resul = new PrfLotProdSupplyPalletSendCE();
                    resul = uow.FreshProductionRepository.PrfLotProdSupplyPallet_Send(obj);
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
                    hub.Invoke("SendMessageSendParihuela",
                        "updateWaitingsendparihuela"
                        );
                }
            }
        }
        #endregion

        #region  Lot Production Calibrated - transferir Pallet
        public PrfLotProdSupplyPalletTransfer PrfLotProdSupplyPalletTransfer_I(PrfLotProdSupplyPalletTransfer obj)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {

                try
                {
                    PrfLotProdSupplyPalletTransfer resul = new PrfLotProdSupplyPalletTransfer();
                    resul = uow.FreshProductionRepository.PrfLotProdSupplyPalletTransfer_I(obj);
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

        #region Lot Production Calibrated Supply - Iniciar Calibrado

        public PrfLotProdCalibratedSupply PrfLotProdCalibratedSupply_Save(PrfLotProdCalibratedSupply obj)
        {

            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {


                    if (obj.LcsID != 0)
                    {
                        uow.FreshProductionRepository.Attach<PrfLotProdCalibratedSupply>(obj);
                    }
                    else
                    {
                        uow.FreshProductionRepository.Add<PrfLotProdCalibratedSupply>(obj);
                    }

                    uow.SaveChangesTransaction();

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
                    hub.Invoke("SendMessageSupplyCalibrator",
                        "updateWaitingsupplycalibrator"
                        );
                }

                return obj;
            }

        }
        #endregion

        #region Lot Production Calibrated Supply - Listar parihuelas abastecidas segun Lot Produccion
        public List<PrfLotProdCalibratedSupplyPalletCE> PrfLotProdCalibratedSupply_S(byte TypeShip, int? RcfID, int? TrnID)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FreshProductionRepository.PrfLotProdCalibratedSupply_S(TypeShip, RcfID, TrnID);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }

        #endregion

        #region Lot Production Calibrated Supply - Pagination

        public DataTableAdapter PrfLotProdCalibratedSupply_P(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FreshProductionRepository.PrfLotProdCalibratedSupply_P(dr);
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

        #region  Lot Production Calibrated - Cerrar Lote Calibrado
        public PrfLotProdSupplyPallet PrfLotProdCalibrated_Close(PrfLotProdSupplyPallet obj)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {

                try
                {
                    PrfLotProdSupplyPallet resul = new PrfLotProdSupplyPallet();
                    resul = uow.FreshProductionRepository.PrfLotProdCalibrated_Close(obj);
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

        #region  Lot Production Calibrated - anular Parihuela
        public PrfLotProdCalibratedSupply PrfLotProdCalibrated_AnulatePal(PrfLotProdCalibratedSupply obj)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {

                try
                {
                    PrfLotProdCalibratedSupply resul = new PrfLotProdCalibratedSupply();
                    resul = uow.FreshProductionRepository.PrfLotProdCalibrated_AnulatePal(obj);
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

        #region Lot Production Calibrated - List Cantidad de Kilos por Lote Calibrado
        public List<PrfLotProdCalibratedKGCE> PrfLotProdCalibratedKG_L(PrfLotProdCalibratedFilter obj)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FreshProductionRepository.PrfLotProdCalibratedKG_L(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion

        #region Lot Production Calibrated - List Cantidad de Kilos por Lote Empaque
        public List<PrfLotProdPackingKGCE> PrfLotProdPackingKG_L(PrfLotProdCalibratedFilter obj)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FreshProductionRepository.PrfLotProdPackingKG_L(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion


        #region Lot Production Calibrated - listar lotes de producción x certificacion pendientes 

        public DataTableAdapter PrfLotProdEarningCertification_P(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FreshProductionRepository.PrfLotProdEarningCertification_P(dr);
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

        #region Lot Production Calibrated - reportes all
        public PrfLotProdCalibratedReportCE PrfLotProdCalibratedReportAll(PrfLotProdCalibratedReportCE obj)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FreshProductionRepository.PrfLotProdCalibratedReportAll(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }

        public DataTable PrfCalibrateReportPdf(PrfReportCalibratePDF obj)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FreshProductionRepository.PrfCalibrateReportPdf(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }

        #endregion
        //#region Lot Production Calibrated - Buscar Lote Produccion por QR
        //public List<PrfLotProdSupplyPalletCE> PrfLotProdSupplyPallet_S(PrfLotProdSupplyPalletCE obj)
        //{
        //    using (IFreshProductionUoW uow = GetUoWInstance())
        //    {
        //        try
        //        {
        //            return uow.FreshProductionRepository.PrfLotProdSupplyPallet_S(obj);
        //        }
        //        catch (Exception ex)
        //        {
        //            LogHelper.Log(LogTarget.File, ex);
        //            throw ex;
        //        }
        //    }
        //}

        //#endregion


        #region Obtener lotes para transferencia de Kilos
        public List<PrfLotProdSupplyPalletSendTransferCE> PrfLotProdSupplyPalletSend_Transfer()
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FreshProductionRepository.PrfLotProdSupplyPalletSend_Transfer();
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion


        #region Obtener lotes para transferencia de Kilos viniendo de walmart
        public List<PrfLotProdSupplyPalletSendTransferCE> PrfLotProdSupplyPalletSend_TransferWalmart()
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FreshProductionRepository.PrfLotProdSupplyPalletSend_TransferWalmart();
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
