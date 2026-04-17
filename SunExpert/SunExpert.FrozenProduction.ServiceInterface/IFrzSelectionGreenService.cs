using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {
        DataTableAdapter FrzSelectionGreen_P(DataTableRequest dt);
        FrzSelectionGreen FrzSelectionGreen_Save(FrzSelectionGreen obj);
    }
}
