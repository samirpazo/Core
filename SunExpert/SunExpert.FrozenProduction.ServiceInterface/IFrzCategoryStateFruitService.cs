using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {
        DataTableAdapter FrzCategoryStateFruit_P(DataTableRequest dt);

        FrzCategoryStateFruit FrzCategoryStateFruit_Save(FrzCategoryStateFruit obj);
    }
}
