using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {
        FrzConfigurationFrozen FrzConfigurationFrozen_Save(FrzConfigurationFrozen obj);
        DataTableAdapter FrzConfigurationFrozen_P(DataTableRequest dr);
    }
}
