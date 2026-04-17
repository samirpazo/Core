using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.TechnicalAssistance.Domain.Customize;

namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceContext
    {
        public List<TasCertificationRequirementCE> TasCertificationRequirement_List(int CsID)
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                "TasCertificationsRequirements_List",
                SqlHelper.SqlParameter("@CsID", CsID)
                );

            List<TasCertificationRequirementCE> list = ObjContext.Translate<TasCertificationRequirementCE>(reader).ToList();

            return list;
        }
    }
}
