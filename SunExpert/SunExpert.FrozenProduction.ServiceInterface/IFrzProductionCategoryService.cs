using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {
        DataTableAdapter FrzProductionCategory_P(DataTableRequest dr);
        List<FrzTypeExitCategoryCE> FrzProductionCategory_L();

        FrzProductionCategory FrzProductionCategory_Save(FrzProductionCategory obj);
    }
}
