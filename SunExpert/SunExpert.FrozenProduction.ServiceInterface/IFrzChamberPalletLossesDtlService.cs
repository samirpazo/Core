using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {
        DataTableAdapter FrzChamberPalletLossesDtl_P(DataTableRequest dt);
    }
}
