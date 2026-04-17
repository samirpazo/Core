using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionContext
    {
        public DataTableAdapter FrzProductionGroup_P(DataTableRequest dt)
        {
            FrzProductionGroupCE usr = dt.GetFilter<FrzProductionGroupCE>();

            var reader = SqlHelper.ExecuteDataReader(
                this
                , "FrzProductionGroup_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("TypeTurn", usr.TypeTurn)

            );
            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<FrzProductionGroupCE> list = ObjContext.Translate<FrzProductionGroupCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
    }
}
