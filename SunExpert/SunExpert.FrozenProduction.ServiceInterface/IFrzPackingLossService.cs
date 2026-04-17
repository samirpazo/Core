using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {
        FrzPackingLoss FrzPackingLoss_save(FrzPackingLoss obj);
    }
}
