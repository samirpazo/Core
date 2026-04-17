using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain.Customize;


namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceContext
    {
        public DataTableAdapter TasVarietybyPagination(DataTableRequest dt)
        {
            TasVarietyCE usr = dt.GetFilter<TasVarietyCE>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "TasVarietyCE_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
               , SqlHelper.SqlParameter("DedID", usr.DedID)
            //, SqlHelper.SqlParameter("IsPrimary", usr.IsPrimary)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();

            reader.NextResult();

            List<TasVarietyCE> list = ObjContext.Translate<TasVarietyCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
    }
}
