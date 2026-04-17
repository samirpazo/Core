using System.Collections.Generic;
using System.Linq;
using Sunexpert.FreshProduction.Domain.Customize.Maintenance;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionContext
    {
        public DataTableAdapter MaintenanceZonLocation_P(DataTableRequest dtr)
        {

            MaintenanceZonLocationCE obj = dtr.GetFilter<MaintenanceZonLocationCE>();

            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "MaintenanceZonLocation_P",
                    SqlHelper.SqlParameter("length", dtr.length),
                    SqlHelper.SqlParameter("Start", dtr.start),
                    SqlHelper.SqlParameter("Column", dtr.orderColumn),
                    SqlHelper.SqlParameter("Dir", dtr.orderDir),
                    SqlHelper.SqlParameter("Search", dtr.searchText),
                    //SqlHelper.SqlParameter("TypeMaintenance", obj.TypeMaintenance),
                    SqlHelper.SqlParameter("DateBegin", obj.DateBegin),
                    SqlHelper.SqlParameter("DateEnd", obj.DateEnd)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<MaintenanceZonLocationCE> list = ObjContext.Translate<MaintenanceZonLocationCE>(reader).ToList();
            DataTableAdapter dta = new DataTableAdapter(dtr.draw, list, rt);
            return dta;


        }
    }
}
