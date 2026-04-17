using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {
        public List<FrzPackingWorkStationRolesDetailCE> FrzPackingWorkStationRoles_L(FrzPackingWorkStationRolesDetailCE obj)
        {
            return _DbContext.FrzPackingWorkStationRoles_L(obj);
        }
        public DataTableAdapter FrzPackingWorkStationRoles_P(DataTableRequest dt)
        {
            return _DbContext.FrzPackingWorkStationRoles_P(dt);
        }
    }
}
