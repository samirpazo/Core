using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.RepositoryInterface.Repository
{
    public partial interface IFrozenProductionRepository
    {
        DataTableAdapter FrzObservationsPacking_P(DataTableRequest dr);
        List<FrzObservationsPackingCE> FrzObservationsPacking_List(FrzObservationsPacking dr);
    }
}
