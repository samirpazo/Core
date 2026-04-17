using System;
using System.Collections.Generic;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.HumanResource.RepositoryInterface.Repository
{
    public partial interface IHumanResourceRepository
    {
        // Professional Recruitment
        DataTableAdapter HmnRecruitmentProcess_P(DataTableRequest dt);
        HmnRecruitmentProcessCE HmnRecruitmentProcess_ByID(int RprID);
        List<HmnCandidateProcessCE> HmnCandidateProcess_ByRprID(int RprID);
        int HmnCandidateProcess_UpdateStatus(int CprID, int CprStatus, string Observation, int UsrUpdateID);
        int HmnCandidateProcess_AdvanceStage(int CprID, int NextStageID, string Observation, int UsrUpdateID);
        List<HmnCandidateStageHistoryCE> HmnCandidateStageHistory_ByCprID(int CprID);
        List<General.Domain.GenDefinitionDetailCE> HmnCandidateProcess_GetInterviewQuestions(int RprID);
        List<HmnCandidateInterviewResponseCE> HmnCandidateProcess_BossApprovalList(int RprID);
        List<HmnCandidateInterviewResponseCE> HmnCandidateProcess_BossApprovalListByResponsible(int PstResponsibleID, bool IsAdmin);
        int HmnCandidateProcess_SetStartDate(int CprID, DateTime CprStartDate, int UsrUpdateID);
        int HmnCandidateProcess_SetNotificationSent(int CprID, bool CprSendNotification, int UsrUpdateID);
        HmnCandidateProcessWelcomeCE HmnCandidateProcess_GetWelcomeData(int CprID);
        List<HmnCandidateInterviewResponseCE> HmnCandidateProcess_ExportInterviewByRequirement(int ReqID);
    }
}
