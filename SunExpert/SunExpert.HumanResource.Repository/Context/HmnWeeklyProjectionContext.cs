using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.HumanResource.Repository
{
    public partial class HumanResourceContext
    {
        #region HmnWeeklyProjection Pagination
        public DataTableAdapter HmnWeeklyProjection_P(DataTableRequest dt)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "HmnWeeklyProjection_P"
                    , SqlHelper.SqlParameter("Length", dt.length)
                    , SqlHelper.SqlParameter("Start", dt.start)
                    , SqlHelper.SqlParameter("Column", dt.orderColumn)
                    , SqlHelper.SqlParameter("Dir", dt.orderDir)
                    , SqlHelper.SqlParameter("Search", dt.searchText)
                );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();
            
            // TODO: Asegurarse que exista la clase List o usar la Entity base
            List<HmnWeeklyProjectionCE> list = ObjContext.Translate<HmnWeeklyProjectionCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
        #endregion

        #region HmnWeeklyProjection List
        public List<HmnWeeklyProjectionCE> HmnWeeklyProjection_L()
        {
            var reader = SqlHelper.ExecuteDataReader(this, "HmnWeeklyProjection_L");
            return ObjContext.Translate<HmnWeeklyProjectionCE>(reader).ToList();
        }
        #endregion
    }
}