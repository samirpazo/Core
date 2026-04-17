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
        #region HmnPublicRecruitmentContactEvent Pagination
        public DataTableAdapter HmnPublicRecruitmentContactEvent_P(DataTableRequest dt)
        {
            var filter = dt.GetFilter<HmnPublicRecruitmentContactEventFilter>();
            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "HmnPublicRecruitmentContactEvent_P"
                    , SqlHelper.SqlParameter("Length", dt.length)
                    , SqlHelper.SqlParameter("Start", dt.start)
                    , SqlHelper.SqlParameter("Column", dt.orderColumn)
                    , SqlHelper.SqlParameter("Dir", dt.orderDir)
                    , SqlHelper.SqlParameter("Search", dt.searchText)
                    , SqlHelper.SqlParameter("MrcID", filter?.MrcID)
                    , SqlHelper.SqlParameter("PmaID", filter?.PmaID)
                    , SqlHelper.SqlParameter("SendStatus", filter?.SendStatus)
                );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();
            
            List<HmnPublicRecruitmentContactEventCE> list = ObjContext.Translate<HmnPublicRecruitmentContactEventCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
        #endregion

        #region HmnPublicRecruitmentContactEvent List
        public List<HmnPublicRecruitmentContactEventCE> HmnPublicRecruitmentContactEvent_L()
        {
            var reader = SqlHelper.ExecuteDataReader(this, "HmnPublicRecruitmentContactEvent_L");
            return ObjContext.Translate<HmnPublicRecruitmentContactEventCE>(reader).ToList();
        }
        #endregion
    }
}