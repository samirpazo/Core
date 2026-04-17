using System.Collections.Generic;
using System.Data;
using System.Linq;
using Sunexpert.FreshProduction.Domain;
using Sunexpert.FreshProduction.Domain.Customize;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionContext
    {

        #region Lot Production Calibrated - Paginated
        public DataTableAdapter PrfLotProdCalibrated_P(DataTableRequest dt)
        {
            PrfReceptionFreshFilter obj = dt.GetFilter<PrfReceptionFreshFilter>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "PrfLotProdCalibrated_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("TypeShip", obj.TypeShip)
                , SqlHelper.SqlParameter("TypeCrop", obj.TypeCrop)
                //samir
                , SqlHelper.SqlParameter("TypeProcessingPlant", obj.TypeProcessingPlant)
                , SqlHelper.SqlParameter("TypeCultive", obj.TypeCultive)
                , SqlHelper.SqlParameter("IsDiscart", obj.IsDiscart)
                , SqlHelper.SqlParameter("CmaID", obj.CmaID)

            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<PrfLotProdCalibratedCE> list = ObjContext.Translate<PrfLotProdCalibratedCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }

        #endregion

        #region Lot Production Calibrated - Search Pallet
        public List<PrfLotProdSupplyPalletCE> PrfLotProdSupplyPallet_S(PrfLotProdSupplyPalletCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "PrfLotProdSupplyPallet_S"
                , SqlHelper.SqlParameter("TypePallet", obj.TypePallet)
                , SqlHelper.SqlParameter("PrsID", obj.PrsID)
                , SqlHelper.SqlParameter("TypeCrop", obj.TypeCrop)
                , SqlHelper.SqlParameter("LppMixed", obj.LppMixed)
                , SqlHelper.SqlParameter("CptID", obj.CptID)
            );

            return ObjContext.Translate<PrfLotProdSupplyPalletCE>(reader).ToList();
        }
        #endregion

        #region Lot Production Calibrated - Listar todos los pallet enviados
        public List<PrfLotProdSupplyPalletSendCE> PrfLotProdSupplyPalletSend_S(PrfLotProdCalibratedFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "PrfLotProdSupplyPalletSend_S"
                , SqlHelper.SqlParameter("PrsID", obj.PrsID)
                , SqlHelper.SqlParameter("TypeCrop", obj.TypeCrop)
                , SqlHelper.SqlParameter("IsRework", obj.IsRework)
                , SqlHelper.SqlParameter("TypeDestiny", obj.TypeDestiny)
                , SqlHelper.SqlParameter("ShowAll", obj.ShowAll)
                , SqlHelper.SqlParameter("Search", obj.Search)
            );

            return ObjContext.Translate<PrfLotProdSupplyPalletSendCE>(reader).ToList();
        }
        #endregion

        #region Lot Production Calibrated - Listar todos los pallet enviados Fsma
        public List<PrfLotProdSupplyPalletSendCE> PrfLotProdSupplyPalletSendM_S(PrfLotProdCalibratedFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "PrfLotProdSupplyPalletSendM_S"
                , SqlHelper.SqlParameter("PrsID", obj.PrsID)
                , SqlHelper.SqlParameter("TypeCrop", obj.TypeCrop)
                , SqlHelper.SqlParameter("IsRework", obj.IsRework)
                , SqlHelper.SqlParameter("IsFsma", obj.IsFsma)
                , SqlHelper.SqlParameter("VrtID", obj.VrtID)
                , SqlHelper.SqlParameter("TypeDestiny", obj.TypeDestiny)

            );

            return ObjContext.Translate<PrfLotProdSupplyPalletSendCE>(reader).ToList();
        }
        #endregion

        #region Lot Production Calibrated - Search Pallet Definicion
        public List<PrfLotProdSupplyPalletCE> PrfLotProdSupplyPalletDed_S(int PrsID, byte TypeCrop)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "PrfLotProdSupplyPalletDed_S"
                , SqlHelper.SqlParameter("PrsID", PrsID)
                , SqlHelper.SqlParameter("TypeCrop", TypeCrop)
            );

            return ObjContext.Translate<PrfLotProdSupplyPalletCE>(reader).ToList();
        }
        #endregion

        #region Lot Production Calibrated - Paginated para Imprimir QR
        public DataTableAdapter PrfLotProdCalibratedPrintQR_P(DataTableRequest dt)
        {

            PrfLotProdCalibratedFilter obj = dt.GetFilter<PrfLotProdCalibratedFilter>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "PrfLotProdSupplyPrintQR_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("TypeDestiny", obj.TypeDestiny)
                , SqlHelper.SqlParameter("cDateInitial", obj.cDateInitial)
                , SqlHelper.SqlParameter("cDateFin", obj.cDateFin)
                , SqlHelper.SqlParameter("Process", obj.Process)
                , SqlHelper.SqlParameter("Hidro", obj.Hidro)
                , SqlHelper.SqlParameter("TypeBsnLine", obj.TypeBsnLine)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<PrfLotProdSupplyPrintQRCE> list = ObjContext.Translate<PrfLotProdSupplyPrintQRCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }

        #endregion

        #region Lot Production Calibrated - Buscar Detalle de Parihuela para imprimir QR
        public List<PrfLotProdSupplyPrintDetailQRCE> PrfLotProdCalibratedDetailPrintQR_S(int LlpID)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "PrfLotProdSupplyPrintQR_S"
                , SqlHelper.SqlParameter("LlpID", LlpID)
            );

            return ObjContext.Translate<PrfLotProdSupplyPrintDetailQRCE>(reader).ToList();
        }
        #endregion

        #region Lot Production Calibrated - enviar Pallet
        public PrfLotProdSupplyPalletSendCE PrfLotProdSupplyPallet_Send(PrfLotProdSupplyPalletArmedCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "PrfLotProdSupplyPalletSend_I"
                , SqlHelper.SqlParameter("TypeDestiny", obj.TypeDestiny)
                , SqlHelper.SqlParameter("TypePallet", obj.TypePallet)
                , SqlHelper.SqlParameter("LppQuantityJaba", obj.LppQuantityJaba)
                , SqlHelper.SqlParameter("xxTypeCrop", obj.xxTypeCrop)
                , SqlHelper.SqlParameter("PrsID", obj.PrsID)
                , SqlHelper.SqlParameter("SecStatus", obj.SecStatus)
                , SqlHelper.SqlParameter("UsrCreateID", obj.UsrCreateID)
                , SqlHelper.SqlParameter("xLlpID", obj.LlpID)
                , SqlHelper.SqlParameter("ScfId", obj.ScfId)
                , SqlHelper.SqlParameter("CptID", obj.CptID)
                , SqlHelper.SqlParameter("TypeBsnLine", obj.TypeBsnLine)
                , SqlHelper.SqlParameter("TypeDestinyPrecise", obj.TypeDestinyPrecise)

            );
            //return null;
            return ObjContext.Translate<PrfLotProdSupplyPalletSendCE>(reader).FirstOrDefault();
        }
        #endregion

        #region Lot Production Calibrated - transferir Pallet
        public PrfLotProdSupplyPalletTransfer PrfLotProdSupplyPalletTransfer_I(PrfLotProdSupplyPalletTransfer obj)
        {

            SqlHelper.ExecuteSqlCommand(this
                , "PrfLotProdSupplyPalletTransfer_I"
                , SqlHelper.SqlParameter("LlpID", obj.LlpID)
                , SqlHelper.SqlParameter("TypeDestinyOld", obj.TypeDestinyOld)
                , SqlHelper.SqlParameter("TypeDestinyNew", obj.TypeDestinyNew)
                , SqlHelper.SqlParameter("ScfId", obj.ScfId)
                , SqlHelper.SqlParameter("LptObservations", obj.LptObservations)
                , SqlHelper.SqlParameter("SecStatus", obj.SecStatus)
                , SqlHelper.SqlParameter("UsrCreateID", obj.UsrCreateID)
                , SqlHelper.SqlParameter("TypeBsnLineOld", obj.TypeBsnLineOld)
                , SqlHelper.SqlParameter("TypeBsnLineNew", obj.TypeBsnLineNew)
            );

            return null;

        }
        #endregion

        #region Lot Production Calibrated Supply - Paginated
        public DataTableAdapter PrfLotProdCalibratedSupply_P(DataTableRequest dt)
        {

            PrfReceptionFreshFilter obj = dt.GetFilter<PrfReceptionFreshFilter>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "PrfLotProdCalibratedSupply_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("xDateInitial", obj.cDateInitial)
                , SqlHelper.SqlParameter("xDateFinal", obj.cDateFin)
                , SqlHelper.SqlParameter("filterAll", obj.filterAll)
                , SqlHelper.SqlParameter("filterClose", obj.filterClose)
                , SqlHelper.SqlParameter("PrfID", obj.PrfID)
                , SqlHelper.SqlParameter("WpbID", obj.WpbID)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<PrfLotProdCalibratedSupplyCE> list = ObjContext.Translate<PrfLotProdCalibratedSupplyCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }

        #endregion

        #region Lot Production Calibrated Supply - Listar parihuelas abastecidas segun Lot Produccion
        public List<PrfLotProdCalibratedSupplyPalletCE> PrfLotProdCalibratedSupply_S(byte TypeShip, int? RcfID, int? TrnID)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "PrfLotProdCalibratedSupply_S"
                , SqlHelper.SqlParameter("RcfID", RcfID)
                , SqlHelper.SqlParameter("TrnID", TrnID)
                , SqlHelper.SqlParameter("TypeShip", TypeShip)
            );

            return ObjContext.Translate<PrfLotProdCalibratedSupplyPalletCE>(reader).ToList();
        }
        #endregion

        #region Lot Production Calibrated - Cerrar Lote Calibrado
        public PrfLotProdSupplyPallet PrfLotProdCalibrated_Close(PrfLotProdSupplyPallet obj)
        {

            SqlHelper.ExecuteSqlCommand(this
                , "PrfLotProdCalibratedClose_U"
                , SqlHelper.SqlParameter("RcfID", obj.RcfID)
                , SqlHelper.SqlParameter("UsrCreateID", obj.UsrCreateID)
                , SqlHelper.SqlParameter("Flag", obj.Flag)
            );

            return obj;

        }
        #endregion

        #region Lot Production Calibrated - Anular Pairuhlea
        public PrfLotProdCalibratedSupply PrfLotProdCalibrated_AnulatePal(PrfLotProdCalibratedSupply obj)
        {

            SqlHelper.ExecuteSqlCommand(this
                , "PrfLotProdCalibrated_AnulatePal"
                , SqlHelper.SqlParameter("RcfID", obj.RcfID)
                , SqlHelper.SqlParameter("LcsID", obj.LcsID)
                , SqlHelper.SqlParameter("UsrCreateID", obj.UsrCreateID)
            );

            return obj;

        }
        #endregion

        #region Lot Production Calibrated - List Cantidad de Kilos por Lote Calibrado
        public List<PrfLotProdCalibratedKGCE> PrfLotProdCalibratedKG_L(PrfLotProdCalibratedFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "PrfLotProdCalibratedKG_L"
                , SqlHelper.SqlParameter("ViewTotal", obj.ViewTotal)
                , SqlHelper.SqlParameter("cDateInitialCal", obj.cDateInitialCal)
                , SqlHelper.SqlParameter("cDateFinCal", obj.cDateFinCal)
                , SqlHelper.SqlParameter("RcfID", obj.RcfID)
                , SqlHelper.SqlParameter("TrnIDCal", obj.TrnIDCal)
            );

            return ObjContext.Translate<PrfLotProdCalibratedKGCE>(reader).ToList();
        }
        #endregion

        #region Lot Production Calibrated - List Cantidad de Kilos por Lote Empaque
        public List<PrfLotProdPackingKGCE> PrfLotProdPackingKG_L(PrfLotProdCalibratedFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "PrfLotProdPackingKG_L"
                , SqlHelper.SqlParameter("ViewTotal", obj.ViewTotal)
                , SqlHelper.SqlParameter("cDateInitialPack", obj.cDateInitialPack)
                , SqlHelper.SqlParameter("cDateFinPack", obj.cDateFinPack)
                , SqlHelper.SqlParameter("RcfID", obj.RcfID)
                , SqlHelper.SqlParameter("TrnIDPack", obj.TrnIDPack)
            );

            return ObjContext.Translate<PrfLotProdPackingKGCE>(reader).ToList();
        }
        #endregion

        #region Lot Production Calibrated - listar lotes de producción x certificacion pendientes 
        public DataTableAdapter PrfLotProdEarningCertification_P(DataTableRequest dt)
        {
            PrfReceptionFreshFilter obj = dt.GetFilter<PrfReceptionFreshFilter>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "PrfLotProdEarningCertification_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("xDateInitial", obj.cDateInitial)
                , SqlHelper.SqlParameter("xDateFinal", obj.cDateFin)
                , SqlHelper.SqlParameter("TypeCrop", obj.TypeCrop)
                , SqlHelper.SqlParameter("TypeCultive", obj.TypeCultive)
                , SqlHelper.SqlParameter("VrtID", obj.VrtID)
                , SqlHelper.SqlParameter("TypeProcessingPlant", obj.TypeProcessingPlant)
                , SqlHelper.SqlParameter("TcrID", obj.TcrID)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<PrfReceptionFreshCE> list = ObjContext.Translate<PrfReceptionFreshCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }

        #endregion


        #region Lot Production Calibrated -reportes all
        public PrfLotProdCalibratedReportCE PrfLotProdCalibratedReportAll(PrfLotProdCalibratedReportCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "PrfLotCalibratedReportAll_R"
                , SqlHelper.SqlParameter("cDateInitial", obj.cDateInitial)
                , SqlHelper.SqlParameter("cDateFin", obj.cDateFin)
            );

            var list = ObjContext.Translate<PrfLotProdCalibratedReportCE>(reader).FirstOrDefault();
            reader.NextResult();

            if (list != null)
            {
                //REGISTRO DE SUCESOS DEL ÁREA DE SELECCIÓN Y CALIBRADO
                list.itemsCalibratedEventSelection = ObjContext.Translate<PrfLotProdCalibratedEventSelectionCE>(reader).ToList();
                reader.NextResult();

                //REPORTE DESCARTE
                list.itemsDataDiscartDamageLot = ObjContext.Translate<PrfLotProdCalibrateDiscardDamageLotCE>(reader).ToList();
                reader.NextResult();

                //REPORTE DE DESCARTE POR PROCEDENCIA
                list.itemsDataDiscartDamageLotDay = ObjContext.Translate<PrfLotProdCalibratedDiscardDamageDayCE>(reader).ToList();
                reader.NextResult();


                //--REPORTE DE CALIBRES DIARIO POR PROCEDENCIA
                list.itemsCaliberDayOrigin = ObjContext.Translate<PrfLotProdCalibratedDaysCE>(reader).ToList();
                reader.NextResult();


                //REPORTE DE CALIBRES POR LP -PRODUCTOR
                list.itemsPercentCalibratedLotProducer = ObjContext.Translate<PrfPercentCalibratedLotProducerCE>(reader).ToList();
                reader.NextResult();

                //REPORTE DE CALIBRES POR PRODUCTOR
                list.itemsPercentCalibratedProducer = ObjContext.Translate<PrfPercentCalibratedProducerCE>(reader).ToList();





                //list.itemsProducer = ObjContext.Translate<PrfLotProdCalibratedReportProducerCE>(reader).ToList();
                //reader.NextResult();

                //list.itemsProducerOrigin = ObjContext.Translate<PrfLotProdCalibratedReportProducerOriginCE>(reader).ToList();
                //reader.NextResult();

                //list.itemsProducerVariety = ObjContext.Translate<PrfLotProdCalibratedReportProducerVarietyCE>(reader).ToList();
                //reader.NextResult();

                //list.itemsProducerTypeCrop = ObjContext.Translate<PrfLotProdCalibratedReportProducerTypeCropCE>(reader).ToList();
                //reader.NextResult();

                //list.itemsDiscartDamagePtje = ObjContext.Translate<PrfLotProdCalibratedDiscartDamagePtjeCE>(reader).ToList();
                //reader.NextResult();

                //list.itemsDiscartDamage = ObjContext.Translate<PrfLotProdCalibratedDiscartDamageCE>(reader).ToList();
                //reader.NextResult();

                //list.itemsDataDiscartDamageLot = ObjContext.Translate<PrfLotProdCalibrateDiscardDamageLotCE>(reader).ToList();
                //reader.NextResult();

                //list.itemsDataDiscartDamageLotDay = ObjContext.Translate<PrfLotProdCalibratedDiscardDamageDayCE>(reader).ToList();
                //reader.NextResult();

                //list.itemsDataDiscartDamageWeekly = ObjContext.Translate<PrfLotProdCalibratedDiscardDamageWeeklyCE>(reader).ToList();
                //reader.NextResult();

                //list.itemsCalibrateProducerDay = ObjContext.Translate<PrfLotProdCalibratedDaysCE>(reader).ToList();
                //reader.NextResult();

                //list.itemsCalibrateProducerWeekly = ObjContext.Translate<PrfLotProdCalibratedWeeklyCE>(reader).ToList();
                //reader.NextResult();

                //list.itemsPercentCalibratedLotProducer = ObjContext.Translate<PrfPercentCalibratedLotProducerCE>(reader).ToList();
                //reader.NextResult();

                //list.itemsPercentCalibratedProducer = ObjContext.Translate<PrfPercentCalibratedProducerCE>(reader).ToList();
                //reader.NextResult();


            }

            return list;
        }


        public DataTable PrfCalibrateReportPdf(PrfReportCalibratePDF obj)
        {
            var reader = SqlHelper.ExecuteToDateTable(this
               , obj.NameProc

               , SqlHelper.SqlParameter("DateBegin", obj.DateBegin)
               , SqlHelper.SqlParameter("VrtID", obj.VrtID)
               , SqlHelper.SqlParameter("TypeCrop", obj.TypeCrop)

           );

            return reader;
        }
        #endregion


        #region Obtener lotes para transferencia de Kilos
        public List<PrfLotProdSupplyPalletSendTransferCE> PrfLotProdSupplyPalletSend_Transfer()
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "PrfLotProdSupplyPalletSend_Transfer"
                );

            List<PrfLotProdSupplyPalletSendTransferCE> list = ObjContext.Translate<PrfLotProdSupplyPalletSendTransferCE>(reader).ToList();

            return list;
        }
        #endregion


        #region Obtener lotes para transferencia de Kilos viniendo de walmart
        public List<PrfLotProdSupplyPalletSendTransferCE> PrfLotProdSupplyPalletSend_TransferWalmart()
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "PrfLotProdSupplyPalletSend_TransferWalmart"
                );

            List<PrfLotProdSupplyPalletSendTransferCE> list = ObjContext.Translate<PrfLotProdSupplyPalletSendTransferCE>(reader).ToList();

            return list;
        }
        #endregion
    }
}
