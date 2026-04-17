using System;
using System.Collections.Generic;
using SunExpert.HumanResource.Domain.Entity;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.HumanResource.RepositoryInterface;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;

namespace SunExpert.HumanResource.Service
{
    public partial class HumanResourceService
    {
        #region Create/Insert HmnRecruitmentProcess
        public HmnRecruitmentProcess HmnRecruitmentProcess_I(HmnRecruitmentProcess obj)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.HumanResourceRepository.Add<HmnRecruitmentProcess>(obj);
                    uow.SaveChangesTransaction();
                    return obj;
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion

        #region List HmnRecruitmentProcess Paginated
        public DataTableAdapter HmnRecruitmentProcess_P(DataTableRequest dt)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.HumanResourceRepository.HmnRecruitmentProcess_P(dt);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion

        #region Get HmnRecruitmentProcess by ID
        public HmnRecruitmentProcessCE HmnRecruitmentProcess_ByID(int RprID)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.HumanResourceRepository.HmnRecruitmentProcess_ByID(RprID);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion

        #region Update HmnRecruitmentProcess
        public HmnRecruitmentProcess HmnRecruitmentProcess_U(HmnRecruitmentProcess obj)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.HumanResourceRepository.Attach<HmnRecruitmentProcess>(obj);
                    uow.SaveChangesTransaction();
                    return obj;
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion

        #region List HmnCandidateProcess by RprID
        public List<HmnCandidateProcessCE> HmnCandidateProcess_ByRprID(int RprID)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.HumanResourceRepository.HmnCandidateProcess_ByRprID(RprID);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion

        #region Create HmnCandidateProcess
        public HmnCandidateProcess HmnCandidateProcess_I(HmnCandidateProcess obj)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.CprID != 0)
                    {
                        uow.HumanResourceRepository.Attach<HmnCandidateProcess>(obj);
                    }
                    else
                    {
                        uow.HumanResourceRepository.Add<HmnCandidateProcess>(obj);
                    }
                    uow.SaveChangesTransaction();
                    return obj;
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion

        #region Update HmnCandidateProcess Status
        public int HmnCandidateProcess_UpdateStatus(int CprID, int CprStatus, string Observation, int UsrUpdateID)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.HumanResourceRepository.HmnCandidateProcess_UpdateStatus(CprID, CprStatus, Observation, UsrUpdateID);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion

        #region Advance HmnCandidateProcess Stage
        public int HmnCandidateProcess_AdvanceStage(int CprID, int NextStageID, string Observation, int UsrUpdateID)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.HumanResourceRepository.HmnCandidateProcess_AdvanceStage(CprID, NextStageID, Observation, UsrUpdateID);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion

        #region List HmnCandidateStageHistory by CprID
        public List<HmnCandidateStageHistoryCE> HmnCandidateStageHistory_ByCprID(int CprID)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.HumanResourceRepository.HmnCandidateStageHistory_ByCprID(CprID);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion

        #region Get Interview Questions by RprID
        public List<SunExpert.General.Domain.GenDefinitionDetailCE> HmnCandidateProcess_GetInterviewQuestions(int RprID)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.HumanResourceRepository.HmnCandidateProcess_GetInterviewQuestions(RprID);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion

        #region Get Boss Approval List by RprID
        public List<HmnCandidateInterviewResponseCE> HmnCandidateProcess_BossApprovalList(int RprID)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.HumanResourceRepository.HmnCandidateProcess_BossApprovalList(RprID);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }

        public List<HmnCandidateInterviewResponseCE> HmnCandidateProcess_BossApprovalListByResponsible(int PstResponsibleID, bool IsAdmin)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.HumanResourceRepository.HmnCandidateProcess_BossApprovalListByResponsible(PstResponsibleID, IsAdmin);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }

        public int HmnCandidateProcess_SetStartDate(int CprID, DateTime CprStartDate, int UsrUpdateID)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.HumanResourceRepository.HmnCandidateProcess_SetStartDate(CprID, CprStartDate, UsrUpdateID);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }

        public int HmnCandidateProcess_SetNotificationSent(int CprID, bool CprSendNotification, int UsrUpdateID)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.HumanResourceRepository.HmnCandidateProcess_SetNotificationSent(CprID, CprSendNotification, UsrUpdateID);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }

        public HmnCandidateProcessWelcomeCE HmnCandidateProcess_GetWelcomeData(int CprID)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.HumanResourceRepository.HmnCandidateProcess_GetWelcomeData(CprID);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }

        public List<HmnCandidateInterviewResponseCE> HmnCandidateProcess_ExportInterviewByRequirement(int ReqID)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.HumanResourceRepository.HmnCandidateProcess_ExportInterviewByRequirement(ReqID);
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
