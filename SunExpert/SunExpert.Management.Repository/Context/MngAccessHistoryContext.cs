using System.Data;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.Management.Domain;

namespace SunExpert.Management.Repository
{
    public partial class ManagementContext
    {
        #region MngInstruction
        public DataTable MngAccessHistoryReport(MngAccessHistoryCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
               , "MngAccessControl_Report",
             SqlHelper.SqlParameter("BeginDate", obj.BeginDate)
                     , SqlHelper.SqlParameter("EndDate", obj.EndDate)
                     , SqlHelper.SqlParameter("NtpID", obj.NtpID)
                     , SqlHelper.SqlParameter("Search", obj.Search)

           );
            DataTable rt = new DataTable();
            rt.Load(reader);
            return rt;
        }
        public MngAccessHistoryCE MngAccessHistoryByPerson(MngAccessHistoryCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "GenPersonCE_AccessControl"
                , SqlHelper.SqlParameter("PrsDocumentNumber", obj.PrsDocumentNumber)
                , SqlHelper.SqlParameter("UsrID", obj.UsrID)
                , SqlHelper.SqlParameter("UsrName", obj.UsrName)
                , SqlHelper.SqlParameter("ControlAccess", obj.TypeControlAccess)
                  , SqlHelper.SqlParameter("RegisterHistory", obj.RegisterHistory)
            );



            MngAccessHistoryCE list = ObjContext.Translate<MngAccessHistoryCE>(reader).FirstOrDefault();

            return list;
        }
        #endregion
    }
}
