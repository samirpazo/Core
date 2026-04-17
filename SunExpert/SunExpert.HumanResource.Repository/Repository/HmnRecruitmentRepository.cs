using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain.Customize;
using System;
using System.Collections.Generic;

namespace SunExpert.HumanResource.Repository
{
    public partial class HumanResourceRepository
    {
        #region Professional Recruitment
        public DataTableAdapter HmnRecruitmentProcess_P(DataTableRequest dt)
        {
            return _DbContext.HmnRecruitmentProcess_P(dt);
        }

        public HmnRecruitmentProcessCE HmnRecruitmentProcess_ByID(int RprID)
        {
            return _DbContext.HmnRecruitmentProcess_ByID(RprID);
        }

        public List<HmnCandidateProcessCE> HmnCandidateProcess_ByRprID(int RprID)
        {
            return _DbContext.HmnCandidateProcess_ByRprID(RprID);
        }

        public int HmnCandidateProcess_UpdateStatus(int CprID, int CprStatus, string Observation, int UsrUpdateID)
        {
            return _DbContext.HmnCandidateProcess_UpdateStatus(CprID, CprStatus, Observation, UsrUpdateID);
        }

        public int HmnCandidateProcess_AdvanceStage(int CprID, int NextStageID, string Observation, int UsrUpdateID)
        {
            return _DbContext.HmnCandidateProcess_AdvanceStage(CprID, NextStageID, Observation, UsrUpdateID);
        }

        public List<HmnCandidateStageHistoryCE> HmnCandidateStageHistory_ByCprID(int CprID)
        {
            return _DbContext.HmnCandidateStageHistory_ByCprID(CprID);
        }

        public List<General.Domain.GenDefinitionDetailCE> HmnCandidateProcess_GetInterviewQuestions(int RprID)
        {
            return _DbContext.HmnCandidateProcess_GetInterviewQuestions(RprID);
        }

        public List<HmnCandidateInterviewResponseCE> HmnCandidateProcess_BossApprovalList(int RprID)
        {
            return _DbContext.HmnCandidateProcess_BossApprovalList(RprID);
        }

        public List<HmnCandidateInterviewResponseCE> HmnCandidateProcess_BossApprovalListByResponsible(int PstResponsibleID, bool IsAdmin)
        {
            return _DbContext.HmnCandidateProcess_BossApprovalListByResponsible(PstResponsibleID, IsAdmin);
        }

        public int HmnCandidateProcess_SetStartDate(int CprID, DateTime CprStartDate, int UsrUpdateID)
        {
            return _DbContext.HmnCandidateProcess_SetStartDate(CprID, CprStartDate, UsrUpdateID);
        }

        public int HmnCandidateProcess_SetNotificationSent(int CprID, bool CprSendNotification, int UsrUpdateID)
        {
            return _DbContext.HmnCandidateProcess_SetNotificationSent(CprID, CprSendNotification, UsrUpdateID);
        }

        public HmnCandidateProcessWelcomeCE HmnCandidateProcess_GetWelcomeData(int CprID)
        {
            return _DbContext.HmnCandidateProcess_GetWelcomeData(CprID);
        }

        public List<HmnCandidateInterviewResponseCE> HmnCandidateProcess_ExportInterviewByRequirement(int ReqID)
        {
            return _DbContext.HmnCandidateProcess_ExportInterviewByRequirement(ReqID);
        }
        #endregion
    }
}
