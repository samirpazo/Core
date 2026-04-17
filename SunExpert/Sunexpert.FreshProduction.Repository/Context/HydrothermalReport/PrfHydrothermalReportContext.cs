using System.Data;
using Sunexpert.FreshProduction.Domain;
using SunExpert.Framework.Sql;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionContext
    {

        public DataTable PrfHydrothermalReport_List(HydrothermalReportCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                    "PrfReporteHydrothermal",
                  SqlHelper.SqlParameter("DateBegin", obj.DateBegin),
                  SqlHelper.SqlParameter("DateEnd", obj.DateEnd)
                );

            DataTable rt = new DataTable();
            rt.Load(reader);
            return rt;
        }
    }
}
