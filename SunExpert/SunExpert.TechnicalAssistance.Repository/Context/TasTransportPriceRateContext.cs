using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;
using SunExpert.TechnicalAssistance.Domain.Customize;
using System.Collections.Generic;
using System.Linq;

namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceContext
    {
        public DataTableAdapter TasTransportPriceRate_P(DataTableRequest dtr)
        {
            TasConfigurationPriseCE flt = dtr.GetFilter<TasConfigurationPriseCE>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "TasTransportPriceRate_P"
                , SqlHelper.SqlParameter("Length", dtr.length)
                , SqlHelper.SqlParameter("Start", dtr.start)
                , SqlHelper.SqlParameter("Column", dtr.orderColumn)
                , SqlHelper.SqlParameter("Dir", dtr.orderDir)
                , SqlHelper.SqlParameter("Search", dtr.searchText)
                , SqlHelper.SqlParameter("TcpID", flt.TcpID)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<TasTransportPriceRate> list = ObjContext.Translate<TasTransportPriceRate>(reader).ToList(); ;

            DataTableAdapter dta = new DataTableAdapter(dtr.draw, list, rt);
            return dta;
        }

        #region Obtener Precios por Localidad
        public List<TasTransportPriceRateCE> TasTransportGetPricesByLocality(TasTransportGetPriceFilter flt)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "TasTransportGetPricesByLocality"
                , SqlHelper.SqlParameter("LocalityID", flt.LocalityID)
                , SqlHelper.SqlParameter("ZoneKM", flt.ZoneKM)
                , SqlHelper.SqlParameter("TypeVehicleBrand", flt.TypeVehicleBrand)
                , SqlHelper.SqlParameter("TypeCultive", flt.TypeCultive)
                , SqlHelper.SqlParameter("TypeTransport", flt.TypeTransport)
                //, SqlHelper.SqlParameter("TypeCultive", flt.TypeCultive)
            //, SqlHelper.SqlParameter("ZoneName", flt.ZoneName)
            //, SqlHelper.SqlParameter("Javas", flt.Javas)
            //, SqlHelper.SqlParameter("PlateID", flt.PlateID)
            );

            List<TasTransportPriceRateCE> list = ObjContext.Translate<TasTransportPriceRateCE>(reader).ToList();
            return list;
        }
        #endregion
    }
}
