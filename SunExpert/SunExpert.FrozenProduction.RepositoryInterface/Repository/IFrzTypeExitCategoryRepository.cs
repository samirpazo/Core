using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.RepositoryInterface.Repository
{
    public partial interface IFrozenProductionRepository
    {
        DataTableAdapter FrzTypeExitCategory_P(DataTableRequest dt);

        List<FrzTypeExitCategoryCE> FrzProductionCategoryID_L(FrzTypeExitCategoryCE obj);

        List<FrzTypeExitCategoryCE> FrzProductionCategoryID_LExit(FrzTypeExitCategoryCE obj);
    }
}
