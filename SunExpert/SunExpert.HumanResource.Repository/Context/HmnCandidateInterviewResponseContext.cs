using SunExpert.Framework.Sql;
using SunExpert.HumanResource.Domain.Customize;
using System.Collections.Generic;
using System.Linq;

namespace SunExpert.HumanResource.Repository
{
    public partial class HumanResourceContext
    {
        #region HmnCandidateInterviewResponse Save
        public int HmnCandidateInterviewResponse_Save(int CprID, string ResponsesJSON, int UsrID)
        {
            var result = SqlHelper.ExecuteDataReader(
                this, "dbo.HmnCandidateInterviewResponse_Save"
                , SqlHelper.SqlParameter("CprID", CprID)
                , SqlHelper.SqlParameter("ResponsesJSON", ResponsesJSON)
                , SqlHelper.SqlParameter("@UsrInterviewerID", UsrID)
            );
            return ObjContext.Translate<int>(result).FirstOrDefault();
        }
        #endregion

        #region HmnCandidateInterviewResponse Get by CprID
        public List<HmnCandidateInterviewResponseCE> HmnCandidateInterviewResponse_ByCprID(int CprID)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this, "dbo.HmnCandidateInterviewResponse_ByCprID"
                , SqlHelper.SqlParameter("CprID", CprID)
            );
            return ObjContext.Translate<HmnCandidateInterviewResponseCE>(reader).ToList();
        }
        #endregion
    }
}
