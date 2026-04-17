using System.Collections.Generic;
using System.Linq;
using Sunexpert.FreshProduction.Domain;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionContext
    {
        #region Color - Paginated
        public DataTableAdapter PrfColor_P(DataTableRequest dt)
        {
            BrixColorCultiveFilter obj = dt.GetFilter<BrixColorCultiveFilter>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "PrfBrixColorCultive_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("VrtID", obj.VrtID)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<PrfBrixColorCultiveCE> list = ObjContext.Translate<PrfBrixColorCultiveCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }

        #endregion
    }
}
