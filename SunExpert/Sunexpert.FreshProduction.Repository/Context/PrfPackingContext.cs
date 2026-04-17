using System;
using System.Collections.Generic;
using System.Linq;
using Sunexpert.FreshProduction.Domain;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Entity;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionContext
    {
        #region Packing - Cargar Clientes
        public List<PrfPackingCustomerCE___> PrfPackingCustomer_S(PrfPackingFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "PrfPackingCustomer_S"
            //, SqlHelper.SqlParameter("search", obj.search)
            );

            return ObjContext.Translate<PrfPackingCustomerCE___>(reader).ToList();
        }
        #endregion

        #region Packing - Cargar Orden Produccion
        public List<PrfPackingOrderProductionCE___> PrfPackingOrderProduction_S(PrfPackingFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "PrfPackingOrderProduction_S"
                , SqlHelper.SqlParameter("UwoCustomerID", obj.UwoCustomerID)
                , SqlHelper.SqlParameter("UwoStatus", obj.UwoStatus)
            //, SqlHelper.SqlParameter("TypeCultive", obj.TypeCultive)
            );

            return ObjContext.Translate<PrfPackingOrderProductionCE___>(reader).ToList();
        }
        #endregion

        public void PrfSapServiceLayer(PrfSAPServiceLayer objSAP)
        {
            SqlHelper.ExecuteSqlCommand(this,
                "PrfSapServiceLayer",
                SqlHelper.SqlParameter("OrdID", objSAP.OrdID),
                SqlHelper.SqlParameter("PltID", objSAP.PltID),
                SqlHelper.SqlParameter("U_SYP_CODPALETA", objSAP.U_SYP_CODPALETA),
                SqlHelper.SqlParameter("U_SYP_FECEMPAQUE", objSAP.U_SYP_FECEMPAQUE),
                SqlHelper.SqlParameter("U_SYP_CODLOTE", objSAP.U_SYP_CODLOTE)
           );

            Console.WriteLine("Hola Mundo");
        }





        //**********************||**||**||*******************************************************

        #region Packing - Paginated
        public DataTableAdapter PrfPacking_P(DataTableRequest dt)
        {
            PrfPackingFilter obj = dt.GetFilter<PrfPackingFilter>();
            List<PrfPackingCE> list;
            int rt = 0;
            //
            if (obj.OrdAreProduction == "")
            {
                list = new List<PrfPackingCE>();
            }
            else
            {
                var reader = SqlHelper.ExecuteDataReader(this
                    , "PrfPacking_P"
                    , SqlHelper.SqlParameter("Length", dt.length)
                    , SqlHelper.SqlParameter("Start", dt.start)
                    , SqlHelper.SqlParameter("Column", dt.orderColumn)
                    , SqlHelper.SqlParameter("Dir", dt.orderDir)
                    , SqlHelper.SqlParameter("Search", dt.searchText)
                    , SqlHelper.SqlParameter("cDateInitial", obj.cDateInitial)
                    , SqlHelper.SqlParameter("cDateFin", obj.cDateFin)
                    , SqlHelper.SqlParameter("ordAreProduction", obj.OrdAreProduction)

                    , SqlHelper.SqlParameter("TypePlantProcessing", obj.TypePlantProcessing)
                    , SqlHelper.SqlParameter("PltState", obj.PltState)
                    , SqlHelper.SqlParameter("TypeCrop", obj.TypeCrop)
                    , SqlHelper.SqlParameter("TypeCultive", obj.TypeCultive)
                    , SqlHelper.SqlParameter("VrtID", obj.VrtID)
                    , SqlHelper.SqlParameter("TypeProductionCenter", obj.TypeProductionCenter)
                    , SqlHelper.SqlParameter("TypeQualityPallet", obj.TypeQualityPallet)
                    , SqlHelper.SqlParameter("TypeStateShipment", obj.TypeStateShipment)

                //, SqlHelper.SqlParameter("typeBalance", obj.cBalance)
                );

                rt = ObjContext.Translate<int>(reader).FirstOrDefault();
                reader.NextResult();

                list = ObjContext.Translate<PrfPackingCE>(reader).ToList();
            }

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }

        #endregion

        #region Packing - Cargar Lote de Produccion
        public List<PrfPackingLotProductionCE> PrfPackingLotProduction_S(PrfPackingFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "PrfPackingLotProduction_S"
                , SqlHelper.SqlParameter("OrdAreProduction", obj.OrdAreProduction)
            );

            return ObjContext.Translate<PrfPackingLotProductionCE>(reader).ToList();
        }
        #endregion

        #region Packing - Cargar Nro Pedido
        public List<PrfPackingOrderCE> PrfPackingOrder_S(PrfPackingFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "PrfPackingOrder_S"
                , SqlHelper.SqlParameter("OrdAreProduction", obj.OrdAreProduction)
                , SqlHelper.SqlParameter("UwoCustomerID", obj.UwoCustomerID)
                , SqlHelper.SqlParameter("UwoOrderProductionID", obj.UwoOrderProductionID)
            );

            return ObjContext.Translate<PrfPackingOrderCE>(reader).ToList();
        }
        #endregion

        #region Packing - Search
        public List<PrfPackingSearchCE> PrfPackingSearch_S(PrfPackingFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "PrfPackingSearch_S"
                , SqlHelper.SqlParameter("OrdAreProduction", obj.OrdAreProduction)
            );

            var list = ObjContext.Translate<PrfPackingSearchCE>(reader).ToList();
            return list;
        }
        #endregion

        #region Packing - Search Parihuela
        public List<PrfPackingStretcherCE> PrfPackingStretcher_S(PrfPackingFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "PrfPackingStretcher_S"
                , SqlHelper.SqlParameter("TypeDestiny", obj.TypeDestiny)
                , SqlHelper.SqlParameter("TypeProcessingPlant", obj.TypeProcessingPlant)
                , SqlHelper.SqlParameter("IsRework", obj.IsRework)
                , SqlHelper.SqlParameter("TypeLineProcess", obj.TypeLineProcess)
                , SqlHelper.SqlParameter("TypeBaler", obj.TypeBaler)
            );

            return ObjContext.Translate<PrfPackingStretcherCE>(reader).ToList();
        }
        #endregion

        #region Packing - Detail
        public List<PrfPackingDetailCE> PrfPackingDetail_S(PrfPackingFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "PrfPackingDetail_S"
                , SqlHelper.SqlParameter("PltID", obj.PltID)
                , SqlHelper.SqlParameter("xPrint", obj.xPrint)
            );

            return ObjContext.Translate<PrfPackingDetailCE>(reader).ToList();
        }
        #endregion


        #region Packing - Actualizar estado subida a sap
        public void PrfPackingUpdateStateSAP(int PltID, string KeyOrderProduction)
        {
            SqlHelper.ExecuteSqlCommand(this,
                "PrfPacking_SAP",
                        SqlHelper.SqlParameter("PltID", PltID)
                    , SqlHelper.SqlParameter("KeyOrderProduction", KeyOrderProduction)
                );
        }
        #endregion

        #region Packing -  Ocultar Parihuela
        public void PrfPackingParihuela_Hide(PrfPackingParihuelaHideCE obj, int UsrUpdateID)
        {
            SqlHelper.ExecuteSqlCommand(this,
                "PrfPackingParihuela_Hide",
                SqlHelper.SqlParameter("LppID", obj.LppID),
                SqlHelper.SqlParameter("RcfID", obj.RcfID),
                SqlHelper.SqlParameter("TypeDestiny", obj.TypeDestiny),
                SqlHelper.SqlParameter("UsrUpdateID", UsrUpdateID)
           );
        }
        #endregion

        //ReEmpaque
        #region RE-Packing - Search
        public List<PrfPackingCE> PrfREPackingSearch_S(PrfPackingFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "PrfPackingRE_S"
                , SqlHelper.SqlParameter("OrdAreProduction", obj.OrdAreProduction)
                , SqlHelper.SqlParameter("cDateInitial", obj.cDateInitial)
                , SqlHelper.SqlParameter("cDateFin", obj.cDateFin)
                , SqlHelper.SqlParameter("TypePlantProcessing", obj.TypePlantProcessing)
                , SqlHelper.SqlParameter("TypeLine", obj.TypeLine)
            );

            return ObjContext.Translate<PrfPackingCE>(reader).ToList();
        }
        #endregion


        #region list para ver las camaras
        public List<PrfPackingCE> PrfPacking_L(byte TypeDestinity)
        {

            var reader = SqlHelper.ExecuteDataReader(this
                , "PrfPacking_L",
                SqlHelper.SqlParameter("TypeDestinyPacking", TypeDestinity)
            );

            List<PrfPackingCE> list = ObjContext.Translate<PrfPackingCE>(reader).ToList();

            return list;

        }
        #endregion

        #region validar si esta subido a SAP
        public List<PrfPackingCE> PrfPackingValidateSAP(int pltID)
        {

            var reader = SqlHelper.ExecuteDataReader(this
                , "PrfPackingValidateSAP",
                SqlHelper.SqlParameter("@pltID", pltID)
            );

            List<PrfPackingCE> list = ObjContext.Translate<PrfPackingCE>(reader).ToList();

            return list;

        }
        #endregion


        public void PrfPacking_ShipmentDetail_U(int PltID, int UsrCreateID)
        {
            SqlHelper.ExecuteSqlCommand(
                    this,
                    "PrfPacking_ShipmentDetail_U",
                    SqlHelper.SqlParameter("PltID"               , PltID),
                    //SqlHelper.SqlParameter("PckID"               , dt.PckID),
                    //SqlHelper.SqlParameter("PppNumberShipment"   , dt.PppNumberShipment),
                    //SqlHelper.SqlParameter("PppPrePackingNumber" , dt.PppPrePackingNumber),
                    //SqlHelper.SqlParameter("IsAggrement"         , dt.IsAggrement),
                    //SqlHelper.SqlParameter("PppPositionNumber"   , dt.PppPositionNumber),
                    //SqlHelper.SqlParameter("OrdID"               , dt.OrdID),
                    //SqlHelper.SqlParameter("UwoCustomerID"       , dt.UwoCustomerID),
                    SqlHelper.SqlParameter("UsrCreateID"         , UsrCreateID)
                );

        }
        public List<PrfPackingDetailCE> SearchLotsUsed(PrfPackingCE obj)
        {

            var reader = SqlHelper.ExecuteDataReader(this
                , "PrfSearchLotsUsed",
                SqlHelper.SqlParameter("@RcfID", obj.RcfID)
                , SqlHelper.SqlParameter("@TypeDestinyPacking", obj.TypeDestinyPacking)
            );

            List<PrfPackingDetailCE> list = ObjContext.Translate<PrfPackingDetailCE>(reader).ToList();

            return list;

        }

        #region Actualizar OrdID en PrfPallet
        public void PrfPacking_UpdateOrd(string OrdID, string OrdIDOLD)
        {
            SqlHelper.ExecuteSqlCommand(
                    this,
                    "PrfPacking_UpdateOrd",
                    SqlHelper.SqlParameter("OrdID", OrdID),
                    SqlHelper.SqlParameter("OrdIDOLD", OrdIDOLD)
                );

        }
        #endregion

        public PrfPackingCE PrfPacking_syncSap(PrfPackingCE obj)
        {

            var reader = SqlHelper.ExecuteDataReader(this
                , "PrfPacking_syncSap"
                , SqlHelper.SqlParameter("@PltID", obj.PltID)
                , SqlHelper.SqlParameter("@UsrCreateID", obj.UsrCreateID)
            );

            PrfPackingCE list = ObjContext.Translate<PrfPackingCE>(reader).FirstOrDefault();

            return list;

        }

        public PrfPackingSAP PrfPackingValidationSAP(PrfPackingSAP obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "PrfPackingValidationSAP"
                , SqlHelper.SqlParameter("OrdID", obj.OrdID)
                , SqlHelper.SqlParameter("PltID", obj.PltID)
            );

            PrfPackingSAP r = ObjContext.Translate<PrfPackingSAP>(reader).FirstOrDefault();

            return r;
        }

        public int GetDocEntryInventoryGenExit(int baseEntry)
        {
            using (var reader = SqlHelper.ExecuteDataReader(this
                , "PrfPackingGetDocEntryInventoryGenExit"
                , SqlHelper.SqlParameter("BaseEntry", baseEntry)
            ))
            {
                return ObjContext.Translate<int>(reader).FirstOrDefault();
            }
        }

        public int GetDocEntryInventoryGenEntry(int baseEntry)
        {
            using (var reader = SqlHelper.ExecuteDataReader(this
                , "PrfPackingGetDocEntryInventoryGenEntry"
                , SqlHelper.SqlParameter("BaseEntry", baseEntry)
            ))
            {
                return ObjContext.Translate<int>(reader).FirstOrDefault();
            }
        }

        #region SAP Progress Tracking - Idempotencia y Control de Concurrencia

        /// <summary>
        /// Obtiene el progreso de SAP para un pallet específico CON BLOQUEO (UPDLOCK)
        /// </summary>
        public PrfPackingSAPProgress GetSAPProgressWithLock(string pltID)
        {
            using (var reader = SqlHelper.ExecuteDataReader(this
                , "PrfPackingSAPProgress_GetWithLock"
                , SqlHelper.SqlParameter("PltID", pltID)
            ))
            {
                return ObjContext.Translate<PrfPackingSAPProgress>(reader).FirstOrDefault();
            }
        }

        /// <summary>
        /// Guarda o actualiza el progreso de SAP
        /// </summary>
        public void SaveSAPProgress(PrfPackingSAPProgress progress)
        {
            SqlHelper.ExecuteSqlCommand(this,
                "PrfPackingSAPProgress_Save",
                SqlHelper.SqlParameter("PspID", progress.PspID),
                SqlHelper.SqlParameter("PltID", progress.PltID),
                SqlHelper.SqlParameter("UwoOrderProductionID", progress.UwoOrderProductionID),
                SqlHelper.SqlParameter("PspProductionOrderAbsEntry", progress.PspProductionOrderAbsEntry),
                SqlHelper.SqlParameter("PspIsProductionOrderCreated", progress.PspIsProductionOrderCreated),
                SqlHelper.SqlParameter("PspIsProductionOrderReleased", progress.PspIsProductionOrderReleased),
                SqlHelper.SqlParameter("PspInventoryExitDocEntry", progress.PspInventoryExitDocEntry),
                SqlHelper.SqlParameter("PspIsInventoryExitCreated", progress.PspIsInventoryExitCreated),
                SqlHelper.SqlParameter("PspInventoryEntryDocEntry", progress.PspInventoryEntryDocEntry),
                SqlHelper.SqlParameter("PspIsInventoryEntryCreated", progress.PspIsInventoryEntryCreated),
                SqlHelper.SqlParameter("PspIsBaseOrderUpdated", progress.PspIsBaseOrderUpdated),
                SqlHelper.SqlParameter("PspIsLocalDBUpdated", progress.PspIsLocalDBUpdated),
                SqlHelper.SqlParameter("PspProcessingStatus", progress.PspProcessingStatus),
                SqlHelper.SqlParameter("PspStatus", progress.PspStatus),
                SqlHelper.SqlParameter("PspProcessingStartTime", progress.PspProcessingStartTime),
                SqlHelper.SqlParameter("PspProcessingUserID", progress.PspProcessingUserID),
                SqlHelper.SqlParameter("PspLastError", progress.PspLastError),
                SqlHelper.SqlParameter("PspRetryCount", progress.PspRetryCount),
                SqlHelper.SqlParameter("UsrCreateID", progress.UsrCreateID),
                SqlHelper.SqlParameter("UsrUpdateID", progress.UsrUpdateID)
            );
        }

        /// <summary>
        /// Desactiva el registro de progreso (cuando se completa exitosamente)
        /// </summary>
        public void ClearSAPProgress(string pltID)
        {
            SqlHelper.ExecuteSqlCommand(this,
                "PrfPackingSAPProgress_Clear",
                SqlHelper.SqlParameter("PltID", pltID)
            );
        }

        #endregion
    }
}
