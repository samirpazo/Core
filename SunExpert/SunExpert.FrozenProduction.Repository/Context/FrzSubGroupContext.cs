using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionContext
    {
        public DataTableAdapter FrzSubGroup_P(DataTableRequest dt)
        {
            FrzSubGroupCE obj = dt.GetFilter<FrzSubGroupCE>();
            var reader = SqlHelper.ExecuteDataReader(
                this,
                    "FrzSubGroup_P"
               , SqlHelper.SqlParameter("Length", dt.length)
               , SqlHelper.SqlParameter("Start", dt.start)
               , SqlHelper.SqlParameter("Column", dt.orderColumn)
               , SqlHelper.SqlParameter("Dir", dt.orderDir)
               , SqlHelper.SqlParameter("Search", dt.searchText)
               , SqlHelper.SqlParameter("TypeGroup", obj.TypeGroup)
            );
            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();

            reader.NextResult();

            List<FrzSubGroupCE> list = ObjContext.Translate<FrzSubGroupCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }

        public List<FrzSubGroupCE> FrzSubGroup_List(FrzSubGroup dr)
        {

            var reader = SqlHelper.ExecuteDataReader(
                this,
                    "FrzSubGroup_List"

               , SqlHelper.SqlParameter("TypeGroup", dr.TypeGroup)
            );

            return ObjContext.Translate<FrzSubGroupCE>(reader).ToList();
        }
    }
}
