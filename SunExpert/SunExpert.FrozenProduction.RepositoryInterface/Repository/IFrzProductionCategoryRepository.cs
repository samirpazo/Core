using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.RepositoryInterface.Repository
{
    public partial interface IFrozenProductionRepository
    {
        DataTableAdapter FrzProductionCategory_P(DataTableRequest dt);
        List<FrzTypeExitCategoryCE> FrzProductionCategory_L();
    }
}
