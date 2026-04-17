using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.FrozenProduction.Domain.Customize;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionContext
    {
        public List<FrzPackingWorkStationRolesDetailCE> FrzPackingWorkStationRoles_L(FrzPackingWorkStationRolesDetailCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
               this
               , "FrzPackingWorkStationRolesDetail_L"
               , SqlHelper.SqlParameter("WsrID", obj.WsrID)


               );

            return ObjContext.Translate<FrzPackingWorkStationRolesDetailCE>(reader).ToList();
        }
    }
}
