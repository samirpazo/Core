using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;


namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceContext
    {
        public DataTableAdapter TaMarginPricebyPagination(DataTableRequest dt)
        {
            TasMarginPriceCE usr = dt.GetFilter<TasMarginPriceCE>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "TasMarginPrice_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
               , SqlHelper.SqlParameter("CfpID", usr.CfpID)
            //, SqlHelper.SqlParameter("IsPrimary", usr.IsPrimary)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();

            reader.NextResult();

            List<TasMarginPriceCE> list = ObjContext.Translate<TasMarginPriceCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
    }
}
