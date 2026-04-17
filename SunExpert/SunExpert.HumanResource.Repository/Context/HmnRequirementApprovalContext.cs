using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.HumanResource.Domain.Entity;
using System.Collections.Generic;
using System.Linq;

namespace SunExpert.HumanResource.Repository
{
    public partial class HumanResourceContext
    {
        #region HmnRequirementApproval Pagination
        public DataTableAdapter HmnRequirementApproval_P(DataTableRequest dt)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "HmnRequirementApproval_P"
                    , SqlHelper.SqlParameter("Length", dt.length)
                    , SqlHelper.SqlParameter("Start", dt.start)
                    , SqlHelper.SqlParameter("Column", dt.orderColumn)
                    , SqlHelper.SqlParameter("Dir", dt.orderDir)
                    , SqlHelper.SqlParameter("Search", dt.searchText)
                );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<HmnRequirementApprovalCE> list = ObjContext.Translate<HmnRequirementApprovalCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
        #endregion

        #region HmnRequirementApproval List
        public List<HmnRequirementApprovalCE> HmnRequirementApproval_L()
        {
            var reader = SqlHelper.ExecuteDataReader(this, "HmnRequirementApproval_L");
            return ObjContext.Translate<HmnRequirementApprovalCE>(reader).ToList();
        }
        #endregion

        #region HmnRequirementApproval ByReqID
        public List<HmnRequirementApprovalCE> HmnRequirementApproval_ByReqID(int reqID)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this
                , "HmnRequirementApproval_ByReqID"
                , SqlHelper.SqlParameter("ReqID", reqID)
            );
            return ObjContext.Translate<HmnRequirementApprovalCE>(reader).ToList();
        }
        #endregion

        #region HmnRequirementApproval Approve
        public void HmnRequirementApproval_Approve(HmnRequirementApproval requirementApproval)
        {
            SqlHelper.ExecuteDataReader(
                this
                , "HmnRequirementApproval_Approve"
                , SqlHelper.SqlParameter("RapID", requirementApproval.RapID)
                , SqlHelper.SqlParameter("UsrID", requirementApproval.UsrCreateID)
                , SqlHelper.SqlParameter("RapStatus", requirementApproval.RapStatus)
                , SqlHelper.SqlParameter("RapObservation", requirementApproval.RapObservation)
                , SqlHelper.SqlParameter("ReqEstBudget", requirementApproval.ReqEstBudget)
                , SqlHelper.SqlParameter("UsrUpdateID", requirementApproval.UsrCreateID)
            );
        }
        #endregion

        #region HmnRequirementApproval SaveBatch
        public void HmnRequirementApproval_SaveBatch(int reqID, string approvalsJson, int usrCreateID)
        {
            SqlHelper.ExecuteDataReader(
                this
                , "HmnRequirementApproval_SaveBatch"
                , SqlHelper.SqlParameter("ReqID", reqID)
                , SqlHelper.SqlParameter("ApprovalsJson", approvalsJson)
                , SqlHelper.SqlParameter("UsrCreateID", usrCreateID)
            );
        }
        #endregion

        #region HmnRequirementApproval GetCircuit
        public List<HmnRequirementApprovalCE> HmnRequirementApproval_GetCircuit(int reqID, int reqPstID)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this
                , "HmnRequirementApproval_GetCircuit"
                , SqlHelper.SqlParameter("ReqID", reqID)
                , SqlHelper.SqlParameter("ReqPstID", reqPstID)
            );
            return ObjContext.Translate<HmnRequirementApprovalCE>(reader).ToList();
        }
        #endregion
    }
}
