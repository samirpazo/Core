using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.RepositoryInterface.Repository
{
    public partial interface IFrozenProductionRepository
    {
        DataTableAdapter FrzLinesPackingOut_P(DataTableRequest dt);

        List<FrzLinesPackingOutCE> FrzLinesPackingOut_L(FrzLinesPackingOut fas);

    }
}
