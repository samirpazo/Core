using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.Logistics.Domain.Customize;
using SunExpert.Security.Domain;

namespace SunExpert.Logistics.Repository.Context
{
    public partial class LogisticsContext
    {
        public DataTableAdapter LgsUser_P(DataTableRequest dr)
        {
            var reader = SqlHelper.ExecuteDataReader(this
               , "LgsUser_P", SqlHelper.SqlParameter("Length", dr.length)
               , SqlHelper.SqlParameter("Start", dr.start)
               , SqlHelper.SqlParameter("Column", dr.orderColumn)
               , SqlHelper.SqlParameter("Dir", dr.orderDir)
               , SqlHelper.SqlParameter("Search", dr.searchText)
           );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();
            DataTableAdapter da = new DataTableAdapter(0, ObjContext.Translate<SecUserCE>(reader).ToList(), rt);

            return da;

        }
        public List<SecUserCE> LgsRequirementPermit_ListUser(LgsRequirementPermitCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
               , "LgsRequirementPermit_ListUser"
               , SqlHelper.SqlParameter("AreID", obj.AreID)
           );


            List<SecUserCE> users = ObjContext.Translate<SecUserCE>(reader).ToList();

            return users;
        }
        public DataTableAdapter LgsRequirementPermit_P(DataTableRequest dr)
        {
            var reader = SqlHelper.ExecuteDataReader(this
               , "LgsRequirementPermit_P"
               , SqlHelper.SqlParameter("Length", dr.length)
               , SqlHelper.SqlParameter("Start", dr.start)
               , SqlHelper.SqlParameter("Column", dr.orderColumn)
               , SqlHelper.SqlParameter("Dir", dr.orderDir)
               , SqlHelper.SqlParameter("Search", dr.searchText)
           );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();
            DataTableAdapter da = new DataTableAdapter(0, ObjContext.Translate<LgsRequirementPermitCE>(reader).ToList(), rt);

            return da;
        }

        public void CopyallPermit(int usrID, string usrs, int update)
        {
            SqlHelper.ExecuteSqlCommand(this
               , "LgsRequirementPermitUser_Copy"
               , SqlHelper.SqlParameter("UsrID", usrID)
                 , SqlHelper.SqlParameter("Users", usrs)
                   , SqlHelper.SqlParameter("UsrUpdate", update)
           );
        }
        public List<LgsRequirementPermitCE> LgsRequirementPermit_ByUser(LgsRequirementPermitCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
               , "LgsRequirementPermit_ByUser"
               , SqlHelper.SqlParameter("UsrID", obj.UsrID)
           );
            return ObjContext.Translate<LgsRequirementPermitCE>(reader).ToList();
        }

    }
}
