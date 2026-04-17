using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Filter;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionContext
    {
        public DataTableAdapter FrzCategoryStateFruit_P(DataTableRequest dt)
        {
            var filter = dt.GetFilter<FrzCategoryStateFruitFilter>();
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "FrzCategoryStateFruit_P"
                    , SqlHelper.SqlParameter("Length", dt.length)
                    , SqlHelper.SqlParameter("Start", dt.start)
                    , SqlHelper.SqlParameter("Column", dt.orderColumn)
                    , SqlHelper.SqlParameter("Dir", dt.orderDir)
                    , SqlHelper.SqlParameter("Search", dt.searchText)
                    , SqlHelper.SqlParameter("TypeCategoryFrozen", filter.TypeCategoryFrozen)
                    , SqlHelper.SqlParameter("TypeCultive", filter.TypeCultive)
                );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();

            reader.NextResult();

            List<FrzCategoryStateFruitCE> list = ObjContext.Translate<FrzCategoryStateFruitCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
    }
}
