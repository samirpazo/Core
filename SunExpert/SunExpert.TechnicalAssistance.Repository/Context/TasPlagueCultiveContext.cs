using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;
namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceContext
    {
        public DataTableAdapter TasPlagueCultiveByPagination(DataTableRequest dt)
        {
            TasPlagueCultiveCE usr = dt.GetFilter<TasPlagueCultiveCE>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "TasPlagueCultive_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                 , SqlHelper.SqlParameter("PlID", usr.PlID)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();

            reader.NextResult();

            List<TasPlagueCultiveCE> list = ObjContext.Translate<TasPlagueCultiveCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
    }
}
