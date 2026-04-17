using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.HumanResource.Domain.Filter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.HumanResource.Repository
{
    public partial class HumanResourceContext
    {
        public DataTableAdapter HmnRemoteTasks_P(DataTableRequest dt)
        {
            HmnRemoteTasksFilter filter = dt.GetFilter<HmnRemoteTasksFilter>();
            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "HmnRemoteTasks_P"
                    , SqlHelper.SqlParameter("Length", dt.length)
                    , SqlHelper.SqlParameter("Start", dt.start)
                    , SqlHelper.SqlParameter("Column", dt.orderColumn)
                    , SqlHelper.SqlParameter("Dir", dt.orderDir)
                    , SqlHelper.SqlParameter("Search", dt.searchText)
                    , SqlHelper.SqlParameter("RtwID", filter.RtwID)
                );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<HmnRemoteTasksCE> list = ObjContext.Translate<HmnRemoteTasksCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
        public List<HmnRemoteTasksCE> HmnRemoteTasks_L(HmnRemoteTasksCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "HmnRemoteTasks_L",
                     SqlHelper.SqlParameter("RtwID", obj.RtwID)
                );
            List<HmnRemoteTasksCE> list = ObjContext.Translate<HmnRemoteTasksCE>(reader).ToList();

            return list;
        }
    }
}
