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
        public DataTableAdapter HdkHelpSubject_P(DataTableRequest dt)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "HdkHelpSubject_P"
                    , SqlHelper.SqlParameter("Length", dt.length)
                    , SqlHelper.SqlParameter("Start", dt.start)
                    , SqlHelper.SqlParameter("Column", dt.orderColumn)
                    , SqlHelper.SqlParameter("Dir", dt.orderDir)
                    , SqlHelper.SqlParameter("Search", dt.searchText)
                );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<HdkHelpSubjectCE> list = ObjContext.Translate<HdkHelpSubjectCE>(reader).ToList();
            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);

            return dta;
        }
        #endregion

        #region Listar
        public List<HdkHelpSubjectCE> HdkHelpSubject_List(HdkHelpSubjectFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "HdkHelpSubject_List"
                );

            List<HdkHelpSubjectCE> list = ObjContext.Translate<HdkHelpSubjectCE>(reader).ToList();
            return list;
        }
        #endregion

    }
}
