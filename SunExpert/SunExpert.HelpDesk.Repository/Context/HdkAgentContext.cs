using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.HelpDesk.Domain.Customize;
using SunExpert.HelpDesk.Domain.Filter;
using SunExpert.Helper.Plugin;

namespace SunExpert.HelpDesk.Repository
{
    public partial class HelpDeskContext
    {
        #region Paginacion
        public DataTableAdapter HdkAgent_P(DataTableRequest dt)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "HdkAgent_P"
                    , SqlHelper.SqlParameter("Length", dt.length)
                    , SqlHelper.SqlParameter("Start", dt.start)
                    , SqlHelper.SqlParameter("Column", dt.orderColumn)
                    , SqlHelper.SqlParameter("Dir", dt.orderDir)
                    , SqlHelper.SqlParameter("Search", dt.searchText)
                );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<HdkAgentCE> list = ObjContext.Translate<HdkAgentCE>(reader).ToList();
            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);

            return dta;
        }
        #endregion

        #region Listar
        public List<HdkAgentCE> HdkAgent_List(HdkAgentFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "HdkAgent_List"
                );

            List<HdkAgentCE> list = ObjContext.Translate<HdkAgentCE>(reader).ToList();
            return list;
        }
        #endregion
    }
}
