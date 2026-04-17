using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {
        FrzProductionGroup FrzProductionGroup_Save(FrzProductionGroup obj);

        DataTableAdapter FrzProductionGroup_P(DataTableRequest dr);
    }
}
