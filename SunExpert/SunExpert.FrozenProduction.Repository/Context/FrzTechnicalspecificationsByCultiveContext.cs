using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.FrozenProduction.Domain.Customize;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionContext
    {
        public List<FrzTechnicalspecificationsByCultiveCE> FrzTechnicalspecificationsByCultive_L(FrzTechnicalspecificationsByCultiveCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this,
                "FrzTechnicalspecificationsByCultive_L",
                SqlHelper.SqlParameter("TypeCultive", obj.TypeCultive)
            );

            List<FrzTechnicalspecificationsByCultiveCE> list = ObjContext.Translate<FrzTechnicalspecificationsByCultiveCE>(reader).ToList();

            return list;
        }
    }
}
