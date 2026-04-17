using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.TechnicalAssistance.Domain.Customize;

namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceContext
    {
        public List<TasGenUbigeeCE> GenUbigee_List(string Search)
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                "GenUbigee_List",
                 SqlHelper.SqlParameter("@Search", Search));
            List<TasGenUbigeeCE> list = ObjContext.Translate<TasGenUbigeeCE>(reader).ToList();
            return list;
        }
    }
}
