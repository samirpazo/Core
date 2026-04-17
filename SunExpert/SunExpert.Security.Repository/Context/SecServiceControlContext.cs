
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.Security.Domain;

namespace SunExpert.Security.Repository
{
    public partial class SecurityContext
    {
        #region SecSystemControl
        public SecServiceControl SecServiceControlByEnabledExecute(SecServiceControl obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "SecServiceControl_EnabledExecute"
                 , SqlHelper.SqlParameter("SrvName", obj.SrvName)
                   , SqlHelper.SqlParameter("SrvDate", obj.SrvDate)
            );

            obj = ObjContext.Translate<SecServiceControl>(reader).FirstOrDefault();

            return obj;
        }
        #endregion
    }
}
