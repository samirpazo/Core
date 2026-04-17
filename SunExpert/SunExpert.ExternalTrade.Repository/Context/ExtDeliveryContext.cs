using SunExpert.ExternalTrade.Domain.Customize;
using SunExpert.ExternalTrade.Domain.Filter;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace SunExpert.ExternalTrade.Repository
{
    public partial class ExternalTradeContext
    {
        #region Paginación Entregas
        public DataTableAdapter ExtDelivery_P(DataTableRequest dtr)
        {
            ExtSaleOrderFilter filter = dtr.GetFilter<ExtSaleOrderFilter>();
            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "DELIVERY_PACKINGLIST_REPORT"
                    , SqlHelper.SqlParameter("length", dtr.length)
                    , SqlHelper.SqlParameter("Start", dtr.start)
                    , SqlHelper.SqlParameter("Column", dtr.orderColumn)
                    , SqlHelper.SqlParameter("Dir", dtr.orderDir)
                    , SqlHelper.SqlParameter("Search", dtr.searchText)
                    , SqlHelper.SqlParameter("DocDateBegin", filter.DocDateBegin)
                    , SqlHelper.SqlParameter("DocDateEnd", filter.DocDateEnd)
                );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<ExtDeliveryCE> list = ObjContext.Translate<ExtDeliveryCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dtr.draw, list, rt);
            return dta;
        }
        #endregion


        #region Pallets Entregas
        public List<ExtDeliveryPalletCE> ExtDeliveryPallets_L(ExtSaleOrderFilter flt)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "DELIVERY_PACKINGLIST_PALLETS"
                    , SqlHelper.SqlParameter("DocEntry", flt.DocEntry)
                );

            List<ExtDeliveryPalletCE> list = ObjContext.Translate<ExtDeliveryPalletCE>(reader).ToList();

            return list;
        }
        #endregion


        #region Summary Entregas
        public List<ExtDeliverySummaryCE> ExtDeliverySummary_L(ExtSaleOrderFilter flt)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "DELIVERY_PACKINGLIST_SUMARY"
                    , SqlHelper.SqlParameter("DocEntry", flt.DocEntry)
                );

            List<ExtDeliverySummaryCE> list = ObjContext.Translate<ExtDeliverySummaryCE>(reader).ToList();

            return list;
        }
        #endregion


        #region Detalle Entregas
        public List<ExtDeliveryDetailCE> ExtDeliveryDetail_L(ExtSaleOrderFilter flt)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "DELIVERY_PACKINGLIST_DETAIL"
                    , SqlHelper.SqlParameter("DocEntry", flt.DocEntry)
                    , SqlHelper.SqlParameter("Sumary", flt.Sumary)
                );

            List<ExtDeliveryDetailCE> list = ObjContext.Translate<ExtDeliveryDetailCE>(reader).ToList();

            return list;
        }
        #endregion


        #region Detalle Entregas
        public DataTable ExtDeliveryDetail_R(ExtSaleOrderFilter filter)
        {
            var reader = SqlHelper.ExecuteDataReader(this
               , "RP_DELIVERY_ODLN"
                     , SqlHelper.SqlParameter("CmpID", filter.CmpID)
                    , SqlHelper.SqlParameter("TypeCultive", filter.TypeCultive)
                    , SqlHelper.SqlParameter("CustomerID", filter.CustomerID)
                    , SqlHelper.SqlParameter("ShowContainers", filter.ShowContainers)
           );
            DataTable rt = new DataTable();
            rt.Load(reader);
            return rt;
        }
        #endregion

        #region Reporte por Contenedor Entregas
        public ExtDeliveryReportContainerCE ExtDeliveryDetail_RContainer(ExtSaleOrderFilter dtr)
        {
            try
            {
                var reader = SqlHelper.ExecuteDataReader(this
                   , "RP_PACKINGLIST_CONTAINER"
                         , SqlHelper.SqlParameter("CmpID", dtr.CmpID)
                        , SqlHelper.SqlParameter("TypeCultive", dtr.TypeCultive)
                        , SqlHelper.SqlParameter("CustomerID", dtr.CustomerID)
                        , SqlHelper.SqlParameter("WeekNumber", dtr.WeekNumber)
                );

                ExtDeliveryReportContainerCE r = new ExtDeliveryReportContainerCE();

                r.Containers = ObjContext
                    .Translate<ExtContainerHeaderCE>(reader)
                    .ToList();

                if (reader.NextResult() && reader.HasRows)
                {
                    r.Detail = ObjContext
                        .Translate<ExtContainerDetailCE>(reader)
                        .ToList();
                }

                if (reader.NextResult() && reader.HasRows)
                {
                    r.TotalByContainer = ObjContext
                        .Translate<ExtContainerTotalCE>(reader)
                        .ToList();
                }

                if (reader.NextResult() && reader.HasRows)
                {
                    r.GrandTotal = ObjContext
                        .Translate<int>(reader)
                        .FirstOrDefault();
                }

                return r;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al generar el reporte por contenedor de entregas.", ex);
            }
        }
        #endregion
    }
}
