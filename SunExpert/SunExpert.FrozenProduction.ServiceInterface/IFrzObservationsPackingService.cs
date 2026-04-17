using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {
        FrzObservationsPacking FrzObservationsPacking_Save(FrzObservationsPacking obj);
        DataTableAdapter FrzObservationsPacking_P(DataTableRequest obj);
        List<FrzObservationsPackingCE> FrzObservationsPacking_List(FrzObservationsPacking obj);
    }
}
