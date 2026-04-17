using System.Collections.Generic;
using System.Linq;
using Sunexpert.FreshProduction.Domain;
using Sunexpert.FreshProduction.Domain.Entity;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;


namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionContext
    {
        #region Paginacion
        public DataTableAdapter PrfArmedFinishedProductHydration_P(DataTableRequest dt)
        {
            PrfArmedFinishedProductHydrationFilter obj = dt.GetFilter<PrfArmedFinishedProductHydrationFilter>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "PrfArmedFinishedProductHydration_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("NumInSale", obj.NumInSale)
                , SqlHelper.SqlParameter("NumInSaleHidro", obj.NumInSaleHidro)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<PrfArmedFinishedProductHydration> list = ObjContext.Translate<PrfArmedFinishedProductHydration>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
        #endregion
    }
}
