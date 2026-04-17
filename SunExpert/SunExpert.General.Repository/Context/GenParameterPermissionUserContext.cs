using SunExpert.Framework.Sql;
using SunExpert.General.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.General.Repository
{
    public partial class GeneralContext
    {
        public List<GenParameterPermissionUser> ParameterPermissionUser_L(GenParameterPermissionUser obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "GenParameterPermissionUser_L"
                    , SqlHelper.SqlParameter("UsrID", obj.UsrID)
            );

            return ObjContext.Translate<GenParameterPermissionUser>(reader).ToList();
        }
    }
}
