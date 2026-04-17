using System.Collections.Generic;
using SunExpert.Framework.Sql;
using SunExpert.TechnicalAssistance.Domain;


namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceContext
    {

        public List<TasVisit> AlertSuppliesNotAllow(int Visit, int user)
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                "SecAlertSuppliesNotAllow_I",
                SqlHelper.SqlParameter("@VstID", Visit),
                 SqlHelper.SqlParameter("@UsrCreateID", user)
                );
            // List<TasVisit> list = ObjContext.Translate<TasVisit>(reader).ToList();
            return null;
        }
    }
}
