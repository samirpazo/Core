using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.General.Domain;

namespace SunExpert.General.Repository
{
    public partial class GeneralContext
    {
        #region GenLevelApproval
        public GenLevelApproval GenLevelApprovalRecord(GenLevelApproval obj)
        {
            return null;// GenLevelApproval.FirstOrDefault(x => x.LvaID == obj.LvaID);
        }
        public List<GenLevelApprovalCE> GenLevelApprovals()
        {
            List<GenLevelApprovalCE> list = new List<GenLevelApprovalCE>();
            SqlParameter[] parameters = new SqlParameter[] { };

            return list = SqlHelper.ExecuteSqlQuery<GenLevelApprovalCE>(this, "GenLevelApproval_List", parameters).ToList();
        }
        #endregion

        #region GenLevelApprovalPosition
        public GenLevelApprovalPosition GenLevelApprovalPositionRecord(GenLevelApprovalPosition obj)
        {
            return null;// GenLevelApprovalPosition.FirstOrDefault(x => x.LapID == obj.LapID);
        }
        public List<GenLevelApprovalPositionCE> GenLevelApprovalPositions(GenLevelApprovalPositionCE obj)
        {
            List<GenLevelApprovalPositionCE> list = new List<GenLevelApprovalPositionCE>();
            SqlParameter[] parameters = new SqlParameter[] {
               SqlHelper.SqlParameter("LvaID",obj.LvaID)
            };

            return list = SqlHelper.ExecuteSqlQuery<GenLevelApprovalPositionCE>(this, "GenLevelApprovalPosition_List", parameters).ToList();
        }
        #endregion
    }
}
