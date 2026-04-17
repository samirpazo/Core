using System;
using System.Collections.Generic;
using SunExpert.HumanResource.Domain.Entity;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.HumanResource.Repository
{
    public partial class HumanResourceRepository
    {
        #region Interview Responses
        public int HmnCandidateInterviewResponse_Save(int CprID, string ResponsesJSON, int UsrID)
        {
            return _DbContext.HmnCandidateInterviewResponse_Save(CprID, ResponsesJSON, UsrID);
        }

        public List<HmnCandidateInterviewResponseCE> HmnCandidateInterviewResponse_ByCprID(int CprID)
        {
            return _DbContext.HmnCandidateInterviewResponse_ByCprID(CprID);
        }
        #endregion
    }
}
