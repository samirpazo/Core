using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.RepositoryInterface.Repository
{
    public partial interface IFrozenProductionRepository
    {
        DataTableAdapter FrzPackingLines_P(DataTableRequest dt);
        List<FrzPackingLinesCE> FrzPackingLines_L(FrzPackingLines fas);
        List<FrzPackingLinesCE> FrzPackingLines_L_Active(FrzPackingLines fas);
    }
}
