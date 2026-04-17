using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {
        FrzDiscardReceptionProcess FrzDiscardReceptionProcess_Save(FrzDiscardReceptionProcess obj);
    }
}
