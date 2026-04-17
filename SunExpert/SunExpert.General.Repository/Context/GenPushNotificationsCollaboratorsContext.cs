using SunExpert.Framework.Sql;
using SunExpert.General.Domain;
using System.Linq;

namespace SunExpert.General.Repository
{
    public partial class GeneralContext
    {
        public GenPushNotificationsCollaborator GenPushNotificationsCollaborator_ByDNI(string ColDNI)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "GenPushNotificationsCollaborator_ByDNI"
                    , SqlHelper.SqlParameter("ColDNI", ColDNI)
                );

            GenPushNotificationsCollaborator dta = ObjContext.Translate<GenPushNotificationsCollaborator>(reader).FirstOrDefault();

            return dta;
        }
    }
}
