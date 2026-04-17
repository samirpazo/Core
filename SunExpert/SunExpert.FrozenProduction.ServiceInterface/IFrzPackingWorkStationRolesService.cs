using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {
        FrzPackingWorkStationRoles FrzPackingWorkStationRoles_Save(FrzPackingWorkStationRoles obj);

        List<FrzPackingWorkStationRolesDetailCE> FrzPackingWorkStationRoles_L(FrzPackingWorkStationRolesDetailCE obj);
        DataTableAdapter FrzPackingWorkStationRoles_P(DataTableRequest dr);
    }
}
