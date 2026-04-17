using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.RepositoryInterface.Repository
{
    public partial interface IFrozenProductionRepository
    {
        DataTableAdapter FrzTypeCutPacking_P(DataTableRequest dt);
        List<FrzTypeCutPackingCE> FrzTypeCutPacking_L(FrzTypeCutPacking fas);
    }
}
