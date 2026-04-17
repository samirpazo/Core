using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.FrozenProduction.Domain;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionContext
    {
        /*public List<FrzPackingWorkStationRolesCE> FrzPackingWorkStationRoles_L(FrzPackingWorkStationRolesCE obj)
        {

            var reader = SqlHelper.ExecuteDataReader(this
                , "FrzPackingWorkStationRoles_L"
                );

            return ObjContext.Translate<FrzPackingWorkStationRolesCE>(reader).ToList();
        }*/


        public DataTableAdapter FrzPackingWorkStationRoles_P(DataTableRequest dt)
        {
            FrzPackingWorkStationRolesCE filter = dt.GetFilter<FrzPackingWorkStationRolesCE>();
            var reader = SqlHelper.ExecuteDataReader(
                this
                , "FrzPackingWorkStationRoles_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<FrzPackingWorkStationRolesCE> list = ObjContext.Translate<FrzPackingWorkStationRolesCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
    }
}
