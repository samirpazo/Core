using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.InformationTechnology.Domain.Customize;
using SunExpert.InformationTechnology.Domain.Entity;
using SunExpert.InformationTechnology.Domain.Filter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.InformationTechnology.Repository
{
    public partial class InformationTechnologyContext
    {
        public DataTableAdapter TicTaskUsers_P(DataTableRequest dt)
        {
            TicTaskUsersFilter filter = dt.GetFilter<TicTaskUsersFilter>();

            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "TicTaskUsers_P"
                    , SqlHelper.SqlParameter("Length", dt.length)
                    , SqlHelper.SqlParameter("Start", dt.start)
                    , SqlHelper.SqlParameter("Column", dt.orderColumn)
                    , SqlHelper.SqlParameter("Dir", dt.orderDir)
                    , SqlHelper.SqlParameter("Search", dt.searchText)
                    , SqlHelper.SqlParameter("TskID", filter.TskID)
                );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<TicTaskUsersCE> list = ObjContext.Translate<TicTaskUsersCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
    }
}
