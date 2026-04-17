using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.FrozenProduction.Domain.Filter;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionContext
    {
        public List<FrzStockMadurationCE> FrzStockMaduration_List()
        {
            var reader = SqlHelper.ExecuteDataReader(
                this,
                "FrzStockMadurationAll_L"
            );

            return ObjContext.Translate<FrzStockMadurationCE>(reader).ToList();
        }


        #region kardex de maduración
        public DataTableAdapter FrzKardexMaturation_P(DataTableRequest dt)
        {
            FrzKardexMaturationFilter filter = dt.GetFilter<FrzKardexMaturationFilter>();

            var reader = SqlHelper.ExecuteDataReader(
                this,
                "FrzKardexMaturation_P"
                 , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("TypeCategoryFrozen", filter.TypeFrozenCategory)
                , SqlHelper.SqlParameter("TypeCultive", filter.TypeCultive)
                , SqlHelper.SqlParameter("VrtID", filter.VrtID)
                , SqlHelper.SqlParameter("Week", filter.Week)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();

            reader.NextResult();

            List<FrzKardexMaturationCE> list = ObjContext.Translate<FrzKardexMaturationCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;

        }
        #endregion

    }
}
