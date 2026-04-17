using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {
        FrzTypeExitCategory FrzTypeExitCategory_Save(FrzTypeExitCategory obj);

        DataTableAdapter FrzTypeExitCategory_P(DataTableRequest dr);

        List<FrzTypeExitCategoryCE> FrzProductionCategoryID_L(FrzTypeExitCategoryCE obj);
        List<FrzTypeExitCategoryCE> FrzProductionCategoryID_LExit(FrzTypeExitCategoryCE obj);
    }
}
