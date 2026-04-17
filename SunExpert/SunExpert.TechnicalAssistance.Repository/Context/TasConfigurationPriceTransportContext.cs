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
        public DataTableAdapter TasConfigurationPriceTransport_P(DataTableRequest dtr)
        {
            TasTransportGetPriceFilter flt = dtr.GetFilter<TasTransportGetPriceFilter>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "TasConfigurationPriceTransport_P"
                , SqlHelper.SqlParameter("Length", dtr.length)
                , SqlHelper.SqlParameter("Start", dtr.start)
                , SqlHelper.SqlParameter("Column", dtr.orderColumn)
                , SqlHelper.SqlParameter("Dir", dtr.orderDir)
                , SqlHelper.SqlParameter("Search", dtr.searchText)
                , SqlHelper.SqlParameter("LocalityID", flt.LocalityID)
                , SqlHelper.SqlParameter("TypeTransport", flt.TypeTransport)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<TasConfigurationPriceTransportCE> list = ObjContext.Translate<TasConfigurationPriceTransportCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dtr.draw, list, rt);
            return dta;
        }


        #region Obtener Precio mediante parámetros
        public TasTransportGetPriceCE TasTransportGetPrice(TasTransportGetPriceFilter flt)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "TasTransportGetPrice"
                , SqlHelper.SqlParameter("LocalityID", flt.LocalityID)
                , SqlHelper.SqlParameter("ZoneID", flt.ZoneID)
                , SqlHelper.SqlParameter("ZoneName", flt.ZoneName)
                , SqlHelper.SqlParameter("ZoneKM", flt.ZoneKM)
                , SqlHelper.SqlParameter("Javas", flt.Javas)
                , SqlHelper.SqlParameter("PlateID", flt.PlateID)
                , SqlHelper.SqlParameter("PlateVehicle", flt.PlateVehicle)
                , SqlHelper.SqlParameter("TypeVehicleBrand", flt.TypeVehicleBrand)
                , SqlHelper.SqlParameter("TypeCultive", flt.TypeCultive)
                , SqlHelper.SqlParameter("Crop", flt.Crop)
                , SqlHelper.SqlParameter("capMin", flt.CapMin)
                , SqlHelper.SqlParameter("CapMax", flt.CapMax)
                , SqlHelper.SqlParameter("TypeTransport", flt.TypeTransport)
                , SqlHelper.SqlParameter("Empaca", flt.Packer)
                , SqlHelper.SqlParameter("ScheduleDate", flt.ScheduleDate)
            );

            TasTransportGetPriceCE obj = ObjContext.Translate<TasTransportGetPriceCE>(reader).FirstOrDefault();
            return obj;
        }
        #endregion

    }
}
