using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.RepositoryInterface.Repository
{
    public partial interface IFrozenProductionRepository
    {
        List<FrzPackingWorkStationRolesDetailCE> FrzPackingWorkStationRoles_L(FrzPackingWorkStationRolesDetailCE obj);
        DataTableAdapter FrzPackingWorkStationRoles_P(DataTableRequest dt);
    }
}
