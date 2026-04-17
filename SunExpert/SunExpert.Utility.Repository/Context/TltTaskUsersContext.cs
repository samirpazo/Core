using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.Utility.Domain.Customize;
using SunExpert.Utility.Domain.Filter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.Utility.Repository
{
    public partial class UtilityContext
    {
        public DataTableAdapter TltTaskUsers_P(DataTableRequest dt)
        {
            TltTaskUsersFilter filter = dt.GetFilter<TltTaskUsersFilter>();

            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "TltTaskUsers_P"
                    , SqlHelper.SqlParameter("Length", dt.length)
                    , SqlHelper.SqlParameter("Start", dt.start)
                    , SqlHelper.SqlParameter("Column", dt.orderColumn)
                    , SqlHelper.SqlParameter("Dir", dt.orderDir)
                    , SqlHelper.SqlParameter("Search", dt.searchText)
                    , SqlHelper.SqlParameter("TskID", filter.TskID)
                );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<TltTaskUsersCE> list = ObjContext.Translate<TltTaskUsersCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
    }
}
