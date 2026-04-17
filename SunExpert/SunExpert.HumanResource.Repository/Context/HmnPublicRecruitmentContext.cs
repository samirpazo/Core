using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.HumanResource.Domain.Filter;
using SunExpert.Helper.Plugin;

namespace SunExpert.HumanResource.Repository
{
    public partial class HumanResourceContext
    {
        #region HmnPublicRecruitment Pagination
        public DataTableAdapter HmnPublicRecruitment_P(DataTableRequest dt)
        {
                var filter = dt.GetFilter<HmnPublicRecruitmentFilter>();
            var reader = SqlHelper.ExecuteDataReader(
                    this
                        , "HmnPublicRecruitment_P"
                    , SqlHelper.SqlParameter("Length", dt.length)
                    , SqlHelper.SqlParameter("Start", dt.start)
                    , SqlHelper.SqlParameter("Column", dt.orderColumn)
                    , SqlHelper.SqlParameter("Dir", dt.orderDir)
                    , SqlHelper.SqlParameter("Search", dt.searchText)
                        , SqlHelper.SqlParameter("MrcID", filter?.MrcID)
                );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();
            
            List<HmnPublicRecruitmentCE> list = ObjContext.Translate<HmnPublicRecruitmentCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
        #endregion

        #region HmnPublicRecruitment List
        public List<HmnPublicRecruitmentCE> HmnPublicRecruitment_L(int? mrcID = null)
        {
              var reader = SqlHelper.ExecuteDataReader(this, "HmnPublicRecruitment_L"
                  , SqlHelper.SqlParameter("MrcID", mrcID));
              return ObjContext.Translate<HmnPublicRecruitmentCE>(reader).ToList();
        }
        #endregion
    }
}