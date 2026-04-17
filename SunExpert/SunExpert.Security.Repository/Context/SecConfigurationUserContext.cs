using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.Security.Domain;

namespace SunExpert.Security.Repository
{
    public partial class SecurityContext
    {
        public SecUserConfigurationCE SecUserConfiguration(int usrID)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "SecUserConfiguration_User"
                , SqlHelper.SqlParameter("UsrID", usrID)
            );

            SecUserConfigurationCE usr = ObjContext.Translate<SecUserConfigurationCE>(reader).FirstOrDefault();

            return usr;
        }
        public SecUserConfigurationCE SecCollaboratorConfiguration(int colID)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "SecUserConfiguration_Collaborator"
                , SqlHelper.SqlParameter("ColID", colID)
            );

            SecUserConfigurationCE usr = ObjContext.Translate<SecUserConfigurationCE>(reader).FirstOrDefault();

            return usr;
        }

    }
}
