using System.Collections.Generic;
using System.Data;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.General.Domain.Customize;
using SunExpert.General.Domain.Entity;
using SunExpert.General.Domain.Filter;
using SunExpert.Helper.Plugin;

namespace SunExpert.General.Repository
{
    public partial class GeneralContext
    {
        public List<GenScrud> GenScrud_L(GenScrudFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "GenScrud_L"
                    , SqlHelper.SqlParameter("SrdNameScrud", obj.SrdNameScrud)
                    , SqlHelper.SqlParameter("UsrCreateID", obj.UsrCreateID)
                );

            List<GenScrud> list = ObjContext.Translate<GenScrud>(reader).ToList();

            return list;
        }
    }
}
