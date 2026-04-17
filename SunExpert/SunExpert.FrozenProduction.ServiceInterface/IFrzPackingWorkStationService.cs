using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {
        DataTableAdapter FrzPackingWorkStation_P(DataTableRequest dr);

        FrzPackingWorkStation FrzPackingWorkStation_Save(FrzPackingWorkStation fas);

        List<FrzPackingWorkStationCE> FrzPackingWorkStation_L(FrzPackingWorkStation fas);
    }
}
