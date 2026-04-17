using System.Collections.Generic;
using System.Linq;
using Sunexpert.FreshProduction.Domain;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionContext
    {

        #region Paginated
        public DataTableAdapter PrfWeighedParamConfig_P(DataTableRequest dt)
        {

            PrfWeighedParamConfigCE obj = dt.GetFilter<PrfWeighedParamConfigCE>();


            var reader = SqlHelper.ExecuteDataReader(this
                , "PrfWeighedParamConfig_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("TypeCultive", obj.TypeCultive)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<PrfWeighedParamConfigCE> list = ObjContext.Translate<PrfWeighedParamConfigCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }

        #endregion
    }
}
