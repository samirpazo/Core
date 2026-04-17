using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.Security.Domain;

namespace SunExpert.Security.Repository
{
    public partial class SecurityContext
    {
        #region Person
        public GenPersonCE GenPersonCEByUserInfo(int usrID)
        {
            GenPersonCE obj;

            var reader = SqlHelper.ExecuteDataReader(this, "GenPersonCE_UserInfo", SqlHelper.SqlParameter("UsrID", usrID));

            obj = ObjContext.Translate<GenPersonCE>(reader).FirstOrDefault();
            reader.NextResult();
            if (obj != null)
                obj.CtrContract = ObjContext.Translate<CtrContractCE>(reader).FirstOrDefault();

            return obj;
        }

        public GenPersonCE GenPersonCEByCollaboratorInfo(int colID)
        {
            GenPersonCE obj;

            var reader = SqlHelper.ExecuteDataReader(this, "GenPersonCE_CollaboratorInfo", SqlHelper.SqlParameter("ColID", colID));

            obj = ObjContext.Translate<GenPersonCE>(reader).FirstOrDefault();
            reader.NextResult();
            if (obj != null)
                obj.CtrContract = ObjContext.Translate<CtrContractCE>(reader).FirstOrDefault();

            return obj;
        }
        #endregion
    }
}
