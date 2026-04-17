using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.Security.Domain;

namespace SunExpert.Security.Repository
{
    public partial class SecurityContext
    {
        #region SecOption
        public SecOption SecOption(int optID)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "SecOption_S"
                , SqlHelper.SqlParameter("OptID", optID)
                );

            SecOption obj = ObjContext.Translate<SecOption>(reader).FirstOrDefault();

            if (obj != null)
            {
                reader.NextResult();
                obj.SecOptionLevel = ObjContext.Translate<SecOptionLevel>(reader).ToList();

                reader.NextResult();
                obj.SecOptionSpecialPermission = ObjContext.Translate<SecOptionSpecialPermission>(reader).ToList();

                reader.NextResult();
                obj.SecOptionTransaction = ObjContext.Translate<SecOptionTransaction>(reader).ToList();
            }

            return obj;
        }
        public List<SecOption> SecOptions(byte secStatus)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "SecOption_List"
                , SqlHelper.SqlParameter("SecStatus", secStatus)
                );

            List<SecOption> obj = ObjContext.Translate<SecOption>(reader).ToList();

            List<SecOption> result = SecOptionByRecursive(obj, null);

            return result;
        }
        public List<SecOption> SecOptionsByUserMenu(int usrID,bool showMobile)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "SecOption_UserMenu"
                , SqlHelper.SqlParameter("UsrID", usrID)
                , SqlHelper.SqlParameter("ShowMobile", showMobile)
                );

            List<SecOption> obj = ObjContext.Translate<SecOption>(reader).ToList();

            List<SecOption> result = SecOptionByRecursive(obj, null);

            return result;
        }
        private List<SecOption> SecOptionByRecursive(List<SecOption> data, SecOption obj)
        {
            List<SecOption> result = new List<SecOption>();

            if (obj == null)
                result.AddRange(data.Where(x => x.OptParent == null));
            else
                result.AddRange(data.Where(x => x.OptParent == obj.OptID));

            if (result.Count > 0)
            {
                result.All(x =>
                {
                    x.SecOptionChild.Clear();
                    x.SecOptionChild = new List<SecOption>(SecOptionByRecursive(data, x));

                    return true;
                });
            }
            return result;
        }

        #endregion

    }
}
