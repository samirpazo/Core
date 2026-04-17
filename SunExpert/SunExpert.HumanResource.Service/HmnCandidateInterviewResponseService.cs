using System;
using System.Collections.Generic;
using SunExpert.HumanResource.Domain.Entity;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.HumanResource.RepositoryInterface;
using SunExpert.Logger;

namespace SunExpert.HumanResource.Service
{
    public partial class HumanResourceService
    {
        #region Save HmnCandidateInterviewResponse
        public int HmnCandidateInterviewResponse_Save(int CprID, string ResponsesJSON, int UsrID)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.HumanResourceRepository.HmnCandidateInterviewResponse_Save(CprID, ResponsesJSON, UsrID);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion

        #region Get HmnCandidateInterviewResponse by CprID
        public List<HmnCandidateInterviewResponseCE> HmnCandidateInterviewResponse_ByCprID(int CprID)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.HumanResourceRepository.HmnCandidateInterviewResponse_ByCprID(CprID);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion
    }
}
