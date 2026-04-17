using SunExpert.Framework.Sql;
using SunExpert.HumanResource.Domain.Customize;
using System.Collections.Generic;
using System.Linq;

namespace SunExpert.HumanResource.Repository
{
    public partial class HumanResourceContext
    {
        #region HmnCandidateProcess Get by RprID
        public List<HmnCandidateProcessCE> HmnCandidateProcess_ByRprID(int RprID)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this, "dbo.HmnCandidateProcess_ByRprID"
                , SqlHelper.SqlParameter("RprID", RprID)
            );
            return ObjContext.Translate<HmnCandidateProcessCE>(reader).ToList();
        }
        #endregion

        #region HmnCandidateProcess Update Status
        public int HmnCandidateProcess_UpdateStatus(int CprID, int CprStatus, string Observation, int UsrUpdateID)
        {
            var result = SqlHelper.ExecuteDataReader(
                this, "dbo.HmnCandidateProcess_UpdateStatus"
                , SqlHelper.SqlParameter("CprID", CprID)
                , SqlHelper.SqlParameter("CprStatus", CprStatus)
                , SqlHelper.SqlParameter("Observation", Observation)
                , SqlHelper.SqlParameter("UsrUpdateID", UsrUpdateID)
            );
            return ObjContext.Translate<int>(result).FirstOrDefault();
        }
        #endregion

        #region HmnCandidateProcess Advance Stage
        public int HmnCandidateProcess_AdvanceStage(int CprID, int NextStageID, string Observation, int UsrUpdateID)
        {
            var result = SqlHelper.ExecuteDataReader(
                this, "dbo.HmnCandidateProcess_AdvanceStage"
                , SqlHelper.SqlParameter("CprID", CprID)
                , SqlHelper.SqlParameter("NextStageID", NextStageID)
                , SqlHelper.SqlParameter("Observation", Observation)
                , SqlHelper.SqlParameter("UsrUpdateID", UsrUpdateID)
            );
            return ObjContext.Translate<int>(result).FirstOrDefault();
        }
        #endregion

        #region HmnCandidateStageHistory Get by CprID
        public List<HmnCandidateStageHistoryCE> HmnCandidateStageHistory_ByCprID(int CprID)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this, "dbo.HmnCandidateStageHistory_ByCprID"
                , SqlHelper.SqlParameter("CprID", CprID)
            );
            return ObjContext.Translate<HmnCandidateStageHistoryCE>(reader).ToList();
        }
        #endregion

        #region HmnCandidateProcess Get Interview Questions by RprID
        public List<General.Domain.GenDefinitionDetailCE> HmnCandidateProcess_GetInterviewQuestions(int RprID)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this, "dbo.HmnCandidateProcess_GetInterviewQuestions"
                , SqlHelper.SqlParameter("RprID", RprID)
            );
            return ObjContext.Translate<General.Domain.GenDefinitionDetailCE>(reader).ToList();
        }
        #endregion

        #region HmnCandidateProcess Boss Approval List
        public List<HmnCandidateInterviewResponseCE> HmnCandidateProcess_BossApprovalList(int RprID)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this, "dbo.HmnCandidateProcess_BossApprovalList"
                , SqlHelper.SqlParameter("RprID", RprID)
            );
            List<HmnCandidateInterviewResponseCE> list =  ObjContext.Translate<HmnCandidateInterviewResponseCE>(reader).ToList();
            return list;
        }

        public List<HmnCandidateInterviewResponseCE> HmnCandidateProcess_BossApprovalListByResponsible(int PstResponsibleID, bool IsAdmin)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this, "dbo.HmnCandidateProcess_BossApprovalListByResponsible"
                , SqlHelper.SqlParameter("PstResponsibleID", PstResponsibleID)
                , SqlHelper.SqlParameter("IsAdmin", IsAdmin)
            );
            List<HmnCandidateInterviewResponseCE> list = ObjContext.Translate<HmnCandidateInterviewResponseCE>(reader).ToList();
            return list;
        }

        public int HmnCandidateProcess_SetStartDate(int CprID, System.DateTime CprStartDate, int UsrUpdateID)
        {
            var result = SqlHelper.ExecuteDataReader(
                this, "dbo.HmnCandidateProcess_SetStartDate"
                , SqlHelper.SqlParameter("CprID", CprID)
                , SqlHelper.SqlParameter("CprStartDate", CprStartDate)
                , SqlHelper.SqlParameter("UsrUpdateID", UsrUpdateID)
            );
            return ObjContext.Translate<int>(result).FirstOrDefault();
        }

        public int HmnCandidateProcess_SetNotificationSent(int CprID, bool CprSendNotification, int UsrUpdateID)
        {
            var result = SqlHelper.ExecuteDataReader(
                this, "dbo.HmnCandidateProcess_SetNotificationSent"
                , SqlHelper.SqlParameter("CprID", CprID)
                , SqlHelper.SqlParameter("CprSendNotification", CprSendNotification)
                , SqlHelper.SqlParameter("UsrUpdateID", UsrUpdateID)
            );
            return ObjContext.Translate<int>(result).FirstOrDefault();
        }

        public HmnCandidateProcessWelcomeCE HmnCandidateProcess_GetWelcomeData(int CprID)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this, "dbo.HmnCandidateProcess_WelcomeData"
                , SqlHelper.SqlParameter("CprID", CprID)
            );
            return ObjContext.Translate<HmnCandidateProcessWelcomeCE>(reader).FirstOrDefault();
        }

        public List<HmnCandidateInterviewResponseCE> HmnCandidateProcess_ExportInterviewByRequirement(int ReqID)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this, "dbo.HmnCandidateProcess_ExportInterviewByRequirement"
                , SqlHelper.SqlParameter("ReqID", ReqID)
            );
            return ObjContext.Translate<HmnCandidateInterviewResponseCE>(reader).ToList();
        }
        #endregion
    }
}
