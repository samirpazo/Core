using Sunexpert.FreshProduction.Domain;
using Sunexpert.FreshProduction.Domain.Customize;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionContext
    {
        #region Packing Shipment - Paginated
        public DataTableAdapter PrfPackingShipment_P(DataTableRequest dt)
        {
            PrfPackingFilter obj = dt.GetFilter<PrfPackingFilter>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "PrfPackingShipment_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("cDateInitial", obj.cDateInitial)
                , SqlHelper.SqlParameter("cDateFin", obj.cDateFin)
                , SqlHelper.SqlParameter("TypeDestiny", obj.TypeDestiny)
                , SqlHelper.SqlParameter("UwoCustomerID", obj.UwoCustomerID)
                , SqlHelper.SqlParameter("TypePlantProcessing", obj.TypePlantProcessing)
                , SqlHelper.SqlParameter("TypeCultive", obj.TypeCultive)
                , SqlHelper.SqlParameter("VrtID", obj.VrtID)
            //, SqlHelper.SqlParameter("TypeCaliber", obj.TypeCaliber)
            //, SqlHelper.SqlParameter("VrtID", obj.VrtID)
                , SqlHelper.SqlParameter("TypeQualityPallet", obj.TypeQualityPallet)


            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<PrfPackingShipmentCE> list = ObjContext.Translate<PrfPackingShipmentCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }

        #endregion



        #region Packing - Generated Pre-Packing Senasa en PDF
        public List<PrfSenasa41CE> PrfPackingPreSenasaGenerated_R(PrfPackingPreSenasaGeneratedCE obj)
        {

            var reader = SqlHelper.ExecuteDataReader(this
                , "PRF_RPT_SENASA41",
                SqlHelper.SqlParameter("OrdID", obj.OrdID),
                SqlHelper.SqlParameter("NumberShipment", obj.NumberShipment)
            );

            List<PrfSenasa41CE> dta = ObjContext.Translate<PrfSenasa41CE>(reader).ToList();

            return dta;

        }
        #endregion

        #region Packing List
        #region Packing Shipment - Paginated
        public DataTableAdapter PrfPackingList_P(DataTableRequest dt)
        {
            PrfPackingFilter obj = dt.GetFilter<PrfPackingFilter>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "PrfPackingList_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("cDateInitial", obj.cDateInitial)
                , SqlHelper.SqlParameter("cDateFin", obj.cDateFin)
                , SqlHelper.SqlParameter("UwoCustomerID", obj.UwoCustomerID)
                , SqlHelper.SqlParameter("TypeProcessingPlant", obj.TypeProcessingPlant)
                , SqlHelper.SqlParameter("TypeDestiny", obj.TypeDestiny)
                , SqlHelper.SqlParameter("TypeDocPrePac", obj.TypeDocPrePac)
                , SqlHelper.SqlParameter("TypeDocSenasa", obj.TypeDocSenasa)
                , SqlHelper.SqlParameter("TypeCultive", obj.TypeCultive)


            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<PrfPalletPrePackingCE> list = ObjContext.Translate<PrfPalletPrePackingCE>(reader).ToList();
            //reader.NextResult();

            //if(list != null)
            //{
            //    foreach (var item in list)
            //    {
            //        item.itemsDetail = ObjContext.Translate<PrfPalletPrePackingDetailCE>(reader).ToList();
            //    }
            //}


            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }

        #endregion
        #region Packing List - Modificar el Estado de Documentacion
        public void PrfPackingList_U_DocStatus(PrfPalletPrePackingCE obj)
        {
            SqlHelper.ExecuteDataReader(
                     this
                     , "PrfPackingList_U_DocStatus"
                     , SqlHelper.SqlParameter("PckID", obj.PckID)
                     , SqlHelper.SqlParameter("TypeDocPrePac", obj.TypeDocPrePac)
                     , SqlHelper.SqlParameter("TypeDocSenasa", obj.TypeDocSenasa)
                     , SqlHelper.SqlParameter("UsrUpdateID", obj.UsrUpdateID)
                 );


        }
        #endregion

        #region Packing - Generated Pre-Packing
        public List<PrfPackingPreGeneratedCE> PrfPackingPreGenerated_R(int PckID)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "PrfPackingGetPrePacking_L",
                SqlHelper.SqlParameter("PckID", PckID)
            );

            List<PrfPackingPreGeneratedCE> list = ObjContext.Translate<PrfPackingPreGeneratedCE>(reader).ToList();

            return list;

        }
        #endregion
        #endregion

        public void PrfPacking_UOrdID(int PckID, int requestID)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "PrfPacking_UordID",
                SqlHelper.SqlParameter("PckID", PckID),
                SqlHelper.SqlParameter("UsrCreateID", requestID)
            );

        }

        public void PrfPackingListPositionMassive_U(List<PrfPalletPrePackingDetail> obj)
        {

            // Crear DataTable que representará el tipo tabla (TVP)
            var dt = new DataTable();
            dt.Columns.Add("PltID", typeof(int));
            dt.Columns.Add("PppPositionNumber", typeof(int));
            dt.Columns.Add("SecStatus", typeof(int));
            dt.Columns.Add("UsrCreateID", typeof(int));

            foreach (var item in obj)
            {
                dt.Rows.Add(item.PltID, item.PppPositionNumber, item.SecStatus, item.UsrCreateID);
            }

            // Crear el parámetro tipo Structured
            var param = new SqlParameter("@Positions", SqlDbType.Structured)
            {
                TypeName = "dbo.PalletPositionType", // nombre exacto del tipo en SQL Server
                Value = dt
            };

            // Ejecutar el SP utilizando el helper
            SqlHelper.ExecuteSqlCommand(this, "PrfPackingListPositionMassive_U", param);

        }

        #region Packing - trazabilidad pallet
        public PrfTraceabilityEuropaCE PrfPackingTraceability_S(int PltID)
        {

            var reader = SqlHelper.ExecuteDataReader(this
                , "PrfPackingTraceabilityEur_S",
                SqlHelper.SqlParameter("PltID", PltID)
            );

            PrfTraceabilityEuropaCE list = ObjContext.Translate<PrfTraceabilityEuropaCE>(reader).FirstOrDefault();

            return list;

        }
        #endregion


        #region update prepackingdetail
        public int PrfPalletPrePackingDetail_U(PrfPalletPrePackingDetailCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "PrfPalletPrePackingDetail_U"
                    , SqlHelper.SqlParameter("PppID", obj.PppID)
                    , SqlHelper.SqlParameter("SecStatus", obj.SecStatus)
                    , SqlHelper.SqlParameter("UsrUpdateID", obj.UsrUpdateID)
                );

            int r = ObjContext.Translate<int>(reader).FirstOrDefault();

            return r;
        }
        #endregion

        #region Packing - Generated Pre-Packing
        public List<PrfPackingShipmentCE> getPrePackingList(PrfPackingShipmentCE filter)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "PrfPackingShipment_List"
                , SqlHelper.SqlParameter("Search", filter.Search)
            //, SqlHelper.SqlParameter("OrdID", filter.OrdID)
            );

            List<PrfPackingShipmentCE> list = ObjContext.Translate<PrfPackingShipmentCE>(reader).ToList();

            return list;

        }
        #endregion
    }
}
