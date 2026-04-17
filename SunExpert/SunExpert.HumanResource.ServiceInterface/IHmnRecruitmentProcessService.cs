using System.Collections.Generic;
using System;
using SunExpert.HumanResource.Domain.Entity;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.Helper.Plugin;
using SunExpert.General.Domain;

namespace SunExpert.HumanResource.ServiceInterface
{
    public partial interface IHumanResourceService
    {
        HmnRecruitmentProcess HmnRecruitmentProcess_I(HmnRecruitmentProcess obj);
        DataTableAdapter HmnRecruitmentProcess_P(DataTableRequest dt);
        HmnRecruitmentProcessCE HmnRecruitmentProcess_ByID(int RprID);
        HmnRecruitmentProcess HmnRecruitmentProcess_U(HmnRecruitmentProcess obj);
        List<HmnCandidateProcessCE> HmnCandidateProcess_ByRprID(int RprID);

        HmnCandidateProcess HmnCandidateProcess_I(HmnCandidateProcess obj);
        int HmnCandidateProcess_UpdateStatus(int CprID, int CprStatus, string Observation, int UsrUpdateID);
        int HmnCandidateProcess_AdvanceStage(int CprID, int NextStageID, string Observation, int UsrUpdateID);
        List<HmnCandidateStageHistoryCE> HmnCandidateStageHistory_ByCprID(int CprID);
        List<GenDefinitionDetailCE> HmnCandidateProcess_GetInterviewQuestions(int RprID);
        List<HmnCandidateInterviewResponseCE> HmnCandidateProcess_BossApprovalList(int RprID);
        List<HmnCandidateInterviewResponseCE> HmnCandidateProcess_BossApprovalListByResponsible(int PstResponsibleID, bool IsAdmin);
        int HmnCandidateProcess_SetStartDate(int CprID, DateTime CprStartDate, int UsrUpdateID);
        int HmnCandidateProcess_SetNotificationSent(int CprID, bool CprSendNotification, int UsrUpdateID);
        HmnCandidateProcessWelcomeCE HmnCandidateProcess_GetWelcomeData(int CprID);
        List<HmnCandidateInterviewResponseCE> HmnCandidateProcess_ExportInterviewByRequirement(int ReqID);
    }
}
