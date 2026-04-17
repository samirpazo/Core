using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;

namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceContext
    {

        #region Transport KmZon



        #region Transport KmZon - Paginated
        public DataTableAdapter TasTransportZonKm_P(DataTableRequest dt)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "TasTransportZonKm_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<TasTransportZonKmCE> list = ObjContext.Translate<TasTransportZonKmCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
        #endregion

        #endregion

        #region Transport Price

        #region Transport Price - Cargar Zonas
        public List<TasTransportPriceZonCE> TasTransportPriceZon_S()
        {

            var reader = SqlHelper.ExecuteDataReader(this
                , "TasTransportPriceZon_S"
            );
            List<TasTransportPriceZonCE> list = ObjContext.Translate<TasTransportPriceZonCE>(reader).ToList();
            return list;

        }
        #endregion

        #region Transport Price - Cargar Vehicle
        public List<TasTransportPriceVehicleCE> TasTransportPriceVehicle_S()
        {

            var reader = SqlHelper.ExecuteDataReader(this
                , "TasTransportPriceVehicle_S"
            );
            List<TasTransportPriceVehicleCE> list = ObjContext.Translate<TasTransportPriceVehicleCE>(reader).ToList();
            return list;

        }
        #endregion

        #region Transport Price - Cargar Parameters
        public List<TasTransportPriceParametersCE> TasTransportPriceParameters_S(TasTransportPriceFilter obj)
        {

            var reader = SqlHelper.ExecuteDataReader(this
                , "TasTransportPriceParameters_S"
                , SqlHelper.SqlParameter("TypeCultive", obj.TypeCultive)
                , SqlHelper.SqlParameter("TypeCoste", obj.TypeCoste)
                , SqlHelper.SqlParameter("ZonID", obj.ZonID)
                , SqlHelper.SqlParameter("Execute", obj.Execute)
                , SqlHelper.SqlParameter("TrpID", obj.TrpID)
            );
            List<TasTransportPriceParametersCE> list = ObjContext.Translate<TasTransportPriceParametersCE>(reader).ToList();
            return list;

        }
        #endregion

        #region Transport Price - Paginated
        public DataTableAdapter TasTransportPrice_P(DataTableRequest dt)
        {

            TasTransportPriceFilter obj = dt.GetFilter<TasTransportPriceFilter>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "TasTransportPrice_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("TypeCultive", obj.TypeCultive)
                , SqlHelper.SqlParameter("ZonID", obj.ZonID)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<TasTransportPriceCE> list = ObjContext.Translate<TasTransportPriceCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
        #endregion

        #endregion

        #region Transport Payment

        #region Transport Payment - Paginated
        public DataTableAdapter TasTransportPayment_P(DataTableRequest dt)
        {

            TasTransportPaymentFilter obj = dt.GetFilter<TasTransportPaymentFilter>();
            //TasTransportPayment_P
            //cDateInitial, cDateFin
            var reader = SqlHelper.ExecuteDataReader(this
                , "SUNEXPERT_AT_PROGRAMACIONCOSECHA"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("FechaInicio ", obj.cDateInitial)
                , SqlHelper.SqlParameter("FechaFin ", obj.cDateFin)
                , SqlHelper.SqlParameter("TypeZonLocationID", obj.TypeZonLocationID)
                , SqlHelper.SqlParameter("ZonID", obj.ZonID)
                , SqlHelper.SqlParameter("TypeCultive", obj.TypeCultive)
                , SqlHelper.SqlParameter("TypeDestination", obj.TypeDestination)
            //, SqlHelper.SqlParameter("VrtID", obj.VrtID)
            //, SqlHelper.SqlParameter("TptEnrollment", obj.TptEnrollment)
            //, SqlHelper.SqlParameter("TypeLoad", obj.TypeLoad)
            //, SqlHelper.SqlParameter("cWeek", obj.cWeek)


            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            //TasTransportPaymentCE
            List<TasHarvestScheduleReceptionCE> list = ObjContext.Translate<TasHarvestScheduleReceptionCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
        #endregion

        #region Transport Payment - Cargar Area
        public List<TasTransportAreCE> TasTransportPaymentAre_S()
        {

            var reader = SqlHelper.ExecuteDataReader(this
                , "TasTransportPaymentAre_S"
            );
            List<TasTransportAreCE> list = ObjContext.Translate<TasTransportAreCE>(reader).ToList();
            return list;

        }
        #endregion

        #region TransportPayment - Obtener Precio y Precio Adicional
        public List<TasTransportPaymentGetPriceCE> TasTransportPaymentGetPrice(string cZonID, string cCultiveID, int cCapacity)
        {

            var reader = SqlHelper.ExecuteDataReader(this
                , "TasTransportPayment_GetPrice_S"
                , SqlHelper.SqlParameter("@cZonID", cZonID)
                , SqlHelper.SqlParameter("@cCultiveID", cCultiveID)
                , SqlHelper.SqlParameter("@cCapacity", cCapacity)
            );
            List<TasTransportPaymentGetPriceCE> list = ObjContext.Translate<TasTransportPaymentGetPriceCE>(reader).ToList();
            return list;

        }
        #endregion

        #region Transport Payment - Obtener Linea de Negocio
        public TasTransportPaymentBusinessLineCE TasTransportBusinessLine_S(int cCosteID)
        {

            var reader = SqlHelper.ExecuteDataReader(this
                , "TasTransportPaymentLineBussiness_S"
                , SqlHelper.SqlParameter("@cCosteID", cCosteID)
            );
            TasTransportPaymentBusinessLineCE list = ObjContext.Translate<TasTransportPaymentBusinessLineCE>(reader).FirstOrDefault();
            return list;

        }
        #endregion

        #region Transport Payment - Update

        public void TasTransportPayment_Up(TasTransportPaymentUp obj)
        {

            SqlHelper.ExecuteSqlCommand(this
               , "TasTransportPayment_U"
               , SqlHelper.SqlParameter("@cPaymentID", obj.cPaymentID)
               , SqlHelper.SqlParameter("@cNumberInvoice", obj.cNumberInvoice)
               , SqlHelper.SqlParameter("@cDateInvoice", obj.cDateInvoice)
               , SqlHelper.SqlParameter("@cDatePayment", obj.cDatePayment)
               , SqlHelper.SqlParameter("@UsrUpdateID", obj.UsrUpdateID)
               , SqlHelper.SqlParameter("@SecStatus", obj.SecStatus)
               , SqlHelper.SqlParameter("@cFlag", obj.cFlag)
           );

        }
        #endregion
        #endregion

        #region Transport Payment Calculate

        #region Transport Payment - Paginated
        public DataTableAdapter TasTransportPaymentCalculate_P(DataTableRequest dt)
        {

            TasTransportPaymentFilter obj = dt.GetFilter<TasTransportPaymentFilter>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "TasTransportPaymentCalculate_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                //, SqlHelper.SqlParameter("cStatePayment", obj.cStatePayment)
                //, SqlHelper.SqlParameter("cCultive", obj.TypeCultive)
                , SqlHelper.SqlParameter("cDateInitial", obj.cDateInitial)
                , SqlHelper.SqlParameter("cDateFin", obj.cDateFin)
                , SqlHelper.SqlParameter("TptEnrollment", obj.TptEnrollment)

            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<TasTransportPaymentCalculateCE> list = ObjContext.Translate<TasTransportPaymentCalculateCE>(reader).ToList();

            //List<TasTransportPaymentCalculateCE> list2 = new List<TasTransportPaymentCalculateCE>();

            //foreach (var item in list.ToList())
            //{
            //    item.cCostPerBag = Math.Round(item.cCostPerBag, 4);
            //    item.cCostPerKilo = Math.Round(item.cCostPerKilo, 4);
            //    item.cCostPerKiloDolar = Math.Round(item.cCostPerKiloDolar, 4);
            //    item.cCostPerKiloReal = Math.Round(item.cCostPerKiloReal, 4);
            //    item.cCostPerKiloDolarReal = Math.Round(item.cCostPerKiloDolarReal, 4);

            //    list2.Add(item);

            //}


            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
        #endregion

        #region Payment Calculate - Obtener Registro
        //Obtener Registros
        public List<TasTransportPaymentCalculateDetailCE> TasTransportPaymentCalculate_S(int PymID)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "TasTransportPaymentCalculate_S"
                , SqlHelper.SqlParameter("PymID", PymID)
            );

            return ObjContext.Translate<TasTransportPaymentCalculateDetailCE>(reader).ToList();
        }
        #endregion

        #endregion

        #region Transport Parameters
        #region Transport Parameters - Paginated
        public DataTableAdapter TasTransportParameters_P(DataTableRequest dt)
        {

            TasTransportPriceFilter obj = dt.GetFilter<TasTransportPriceFilter>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "TasTransportParameters_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("TypeCultive", obj.TypeCultive)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<TasTransportParametersCE> list = ObjContext.Translate<TasTransportParametersCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
        #endregion
        #endregion
    }
}
