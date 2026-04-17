using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain.Customize;
using System.Collections.Generic;
using System.Linq;

namespace SunExpert.HumanResource.Repository
{
    public partial class HumanResourceContext
    {
        #region HmnRecruitmentProcess Pagination
        public DataTableAdapter HmnRecruitmentProcess_P(DataTableRequest dt)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "dbo.HmnRecruitmentProcess_P"
                    , SqlHelper.SqlParameter("Length", dt.length)
                    , SqlHelper.SqlParameter("Start", dt.start)
                    , SqlHelper.SqlParameter("Column", dt.orderColumn)
                    , SqlHelper.SqlParameter("Dir", dt.orderDir)
                    , SqlHelper.SqlParameter("Search", dt.searchText)
                );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<HmnRecruitmentProcessCE> list = ObjContext.Translate<HmnRecruitmentProcessCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
        #endregion

        #region HmnRecruitmentProcess Get by ID
        public HmnRecruitmentProcessCE HmnRecruitmentProcess_ByID(int RprID)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this, "dbo.HmnRecruitmentProcess_ByID"
                , SqlHelper.SqlParameter("RprID", RprID)
            );
            return ObjContext.Translate<HmnRecruitmentProcessCE>(reader).FirstOrDefault();
        }
        #endregion
    }
}
