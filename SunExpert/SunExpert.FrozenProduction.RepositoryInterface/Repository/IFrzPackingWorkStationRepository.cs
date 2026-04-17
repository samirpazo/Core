using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.RepositoryInterface.Repository
{
    public partial interface IFrozenProductionRepository
    {
        DataTableAdapter FrzPackingWorkStation_P(DataTableRequest dt);
        List<FrzPackingWorkStationCE> FrzPackingWorkStation_L(FrzPackingWorkStation fas);
    }
}
