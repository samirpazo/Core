using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.General.Domain.Customize;
using SunExpert.General.Domain.Entity;

namespace SunExpert.General.Repository
{
    public partial class GeneralContext
    {
        public List<GenPersonZonCE> GenPersonZon_List(string Search)
        {

            var reader = SqlHelper.ExecuteDataReader(this
                , "GenPersonZon_L"
                 , SqlHelper.SqlParameter("Search", Search)
            );
            List<GenPersonZonCE> list = ObjContext.Translate<GenPersonZonCE>(reader).ToList();
            return list;

        }

        public List<GenPersonSubZon> GenPersonSubZon_List(int PszZonID)
        {

            var reader = SqlHelper.ExecuteDataReader(this
                , "GenPersonSubZon_L"
                 , SqlHelper.SqlParameter("PszZonID", PszZonID)
            );
            List<GenPersonSubZon> list = ObjContext.Translate<GenPersonSubZon>(reader).ToList();
            return list;

        }
    }
}
