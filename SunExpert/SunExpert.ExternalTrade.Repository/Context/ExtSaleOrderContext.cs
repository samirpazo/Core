using SunExpert.ExternalTrade.Domain.Customize;
using SunExpert.ExternalTrade.Domain.Filter;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using System.Collections.Generic;
using System.Linq;

namespace SunExpert.ExternalTrade.Repository
{
    public partial class ExternalTradeContext
    {
        #region Paginación de orden de venta
        public DataTableAdapter ExtSaleOrder_P(DataTableRequest dtr)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "ExtSaleOrder_P"
                    , SqlHelper.SqlParameter("length", dtr.length)
                    , SqlHelper.SqlParameter("Start", dtr.start)
                    , SqlHelper.SqlParameter("Column", dtr.orderColumn)
                    , SqlHelper.SqlParameter("Dir", dtr.orderDir)
                    , SqlHelper.SqlParameter("Search", dtr.searchText)
                );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<ExtSaleOrderCE> list = ObjContext.Translate<ExtSaleOrderCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dtr.draw, list, rt);
            return dta;
        }

        public DataTableAdapter ExtSaleOrder_POV(DataTableRequest dtr)
        {
            ExtSaleOrderFilter filter = dtr.GetFilter<ExtSaleOrderFilter>();
            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "ExtSaleOrder_POV"
                    , SqlHelper.SqlParameter("length", dtr.length)
                    , SqlHelper.SqlParameter("Start", dtr.start)
                    , SqlHelper.SqlParameter("Column", dtr.orderColumn)
                    , SqlHelper.SqlParameter("Dir", dtr.orderDir)
                    , SqlHelper.SqlParameter("Search", dtr.searchText)
                    , SqlHelper.SqlParameter("DocDateBegin", filter.DocDateBegin)
                    , SqlHelper.SqlParameter("DocDateEnd", filter.DocDateEnd)
                    , SqlHelper.SqlParameter("ViewScheduled", filter.ViewScheduled)
                    , SqlHelper.SqlParameter("ScheduledDate", filter.ScheduledDate)
                );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<ExtSaleOrderOVCE> list = ObjContext.Translate<ExtSaleOrderOVCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dtr.draw, list, rt);
            return dta;
        }
        #endregion

        #region Paginacion de detalle de orden de venta
        public List<ExtSaleOrderDetailCE> ExtSaleOrderDetail_SearchByDocentry(ExtSaleOrderCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "ExtSaleOrderDetail_SearchByDocentry"
                    , SqlHelper.SqlParameter("DocEntry", obj.DocEntry)
                );

            List<ExtSaleOrderDetailCE> list = ObjContext.Translate<ExtSaleOrderDetailCE>(reader).ToList();

            return list;
        }
        #endregion

        public ExtSaleOrderOVCE ExtSaleOrderDetail_OSByDocEntry(ExtSaleOrderOVCE obj)
        {

            var reader = SqlHelper.ExecuteDataReader(this
                , "ExtSaleOrderDetail_OSByDocEntry"
                , SqlHelper.SqlParameter("DocEntry", obj.DocEntry)
            );

            ExtSaleOrderOVCE r = ObjContext.Translate<ExtSaleOrderOVCE>(reader).FirstOrDefault();
            reader.NextResult();
            if (r != null)
            {
                r.ExtSaleOrderDetails = ObjContext.Translate<ExtSaleOrderDetailOVCE>(reader).ToList();
                reader.NextResult();
            }
            return r;
        }
        public List<ExtSaleOrderDefinitionCE> ExtSaleOrder_listSelected(ExtSaleOrderDefinitionCE obj)
        {
            string sp = "";

            if (obj.selected == "U_SYP_MDMT")
            {
                sp = "ExtSaleOrder_listMTraslado";
            }
            else if (obj.selected == "U_SYP_OL")
            {
                sp = "ExtSaleOrder_listLogisticsol";
            }
            else if (obj.selected == "U_SYP_CAMPANA")
            {
                sp = "ExtSaleOrder_listCampaign";
            }
            else if (obj.selected == "U_SYP_AREAPROD")
            {
                sp = "ExtSaleOrder_listArea";
            }
            else if (obj.selected == "U_SYP_NAVIERA")
            {
                sp = "ExtSaleOrder_listNaviera";
            }
            else if (obj.selected == "U_SYP_TEMPBL")
            {
                sp = "ExtSaleOrder_listTempbl";
            }
            else if (obj.selected == "U_SYP_COD_CERT")
            {
                sp = "ExtSaleOrder_listCodCert";
            }
            else if (obj.selected == "U_SYP_PTOEMBARQUE")
            {
                sp = "ExtSaleOrder_listPtoEmbarque";
            }
            else if (obj.selected == "U_SUN_HUMIDITY")
            {
                sp = "ExtSaleOrder_listHumidity";
            }
            else if (obj.selected == "U_SUN_ATMOSPHERE")
            {
                sp = "ExtSaleOrder_listAtmosphere";
            }
            else if (obj.selected == "U_SUN_PLAPROCESADORA")
            {
                sp = "ExtSaleOrder_listPlantProcess";
            }

            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , sp
                );

            List<ExtSaleOrderDefinitionCE> list = ObjContext.Translate<ExtSaleOrderDefinitionCE>(reader).ToList();

            return list;
        }

        public List<ExtSaleOrderDefinitionCE> ExtSaleOrder_listModalSearch(ExtSaleOrderDefinitionCE obj)
        {
            System.Data.Common.DbDataReader reader = null;
            string sp = "";

            if (obj.selected == "U_SYP_PTODESTINO")
            {
                sp = "ExtSaleOrder_listPtoDestination";
                reader = SqlHelper.ExecuteDataReader(
                    this
                    , sp
                    , SqlHelper.SqlParameter("CardCode", obj.extraParam)
                );
            }
            else if (obj.selected == "U_SUN_PTOP_U")
            {
                sp = "ExtSaleOrder_listUbigeo";
                reader = SqlHelper.ExecuteDataReader(
                    this
                    , sp
                );
            }
            else if (obj.selected == "U_SYP_MDFN")
            {
                sp = "ExtSaleOrder_listMDFN";
                reader = SqlHelper.ExecuteDataReader(
                    this
                    , sp
                );
            }
            else if (obj.selected == "U_SYP_MDFC")
            {
                sp = "ExtSaleOrder_listMDFC";
                reader = SqlHelper.ExecuteDataReader(
                    this
                    , sp
                    , SqlHelper.SqlParameter("DriverName", obj.extraParam)
                );
            }
            else if (obj.selected == "U_SYP_MDNT")
            {
                sp = "ExtSaleOrder_listMDNT";
                reader = SqlHelper.ExecuteDataReader(
                    this
                    , sp
                );
            }
            else if (obj.selected == "U_SYP_MDRT")
            {
                sp = "ExtSaleOrder_listMDRT";
                reader = SqlHelper.ExecuteDataReader(
                    this
                    , sp
                    , SqlHelper.SqlParameter("U_SYP_MDNT", obj.extraParam)
                );
            }
            else if (obj.selected == "U_SYP_MDVN")
            {
                sp = "ExtSaleOrder_listMDVN";
                reader = SqlHelper.ExecuteDataReader(
                    this
                    , sp
                );
            }
            else if (obj.selected == "U_SYP_ALMOL")
            {
                sp = "ExtSaleOrder_listALMOL";
                reader = SqlHelper.ExecuteDataReader(
                    this
                    , sp
                );
            }
            else if (obj.selected == "U_SYP_DIROL")
            {
                sp = "ExtSaleOrder_listDIROL";
                reader = SqlHelper.ExecuteDataReader(
                    this
                    , sp
                    , SqlHelper.SqlParameter("ALMOL", obj.extraParam)
                );
            }
            else if (obj.selected == "U_SYP_RUCOL")
            {
                sp = "ExtSaleOrder_listRUCOL";
                reader = SqlHelper.ExecuteDataReader(
                    this
                    , sp
                    , SqlHelper.SqlParameter("ALMOL", obj.extraParam)
                );
            }
            else if (obj.selected == "U_SYP_NAVE")
            {
                sp = "ExtSaleOrder_listNAVE";
                reader = SqlHelper.ExecuteDataReader(
                    this
                    , sp
                );
            }
            else if (obj.selected == "U_SYP_COMENTARIOS")
            {
                sp = "ExtSaleOrder_listComments";
                reader = SqlHelper.ExecuteDataReader(
                    this
                    , sp
                );
            }
            else if (obj.selected == "U_SUN_DIRDESPACHO")
            {
                sp = "ExtSaleOrder_listDirDespacho";
                reader = SqlHelper.ExecuteDataReader(
                    this
                    , sp
                );
            }

            List<ExtSaleOrderDefinitionCE> list = new List<ExtSaleOrderDefinitionCE>();

            if (reader != null)
            {
                list = ObjContext.Translate<ExtSaleOrderDefinitionCE>(reader).ToList();
            }

            return list;
        }

        public ExtSaleOrderCE ExtSaleOrder_SearchForGuideByDocNum(ExtSaleOrderCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "ExtSaleOrder_SearchForGuideByDocNum"
                    , SqlHelper.SqlParameter("DocNum", obj.DocNum)
                );

            ExtSaleOrderCE result = ObjContext.Translate<ExtSaleOrderCE>(reader).FirstOrDefault();
            return result;
        }

        #region Obtener número de guía (RegSerie-RegNumber) asociada a OV por DocEntry
        public string ExtSaleOrder_GetGuiaNumberByDocEntry(int docEntry)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "ExtSaleOrder_GetGuiaNumberByDocEntry"
                    , SqlHelper.SqlParameter("DocEntry", docEntry)
                );

            // El SP retorna una sola fila con el campo GuiaNumber (ej: "T020-6029")
            var result = ObjContext.Translate<ExtSaleOrderDefinitionCE>(reader).FirstOrDefault();
            return result?.value;
        }
        #endregion

    }
}
