using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.General.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.General.Repository
{
    public partial class GeneralContext
    {
        public DataTableAdapter GenSystem_P(DataTableRequest dt)
        {
            GenSystemCE filter = dt.GetFilter<GenSystemCE>();
            var reader = SqlHelper.ExecuteDataReader(this
                , "GenSystem_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                    , SqlHelper.SqlParameter("ZncID", filter.ZncID)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<GenSystemCE> list = ObjContext.Translate<GenSystemCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
    }
}
