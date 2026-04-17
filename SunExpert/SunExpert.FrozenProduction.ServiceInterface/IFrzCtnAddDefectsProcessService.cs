using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {
        //List<FrzCtnAddDefectsProcessCE> list();
        FrzCtnAddDefectsProcess FrzCtnAddDefectsProcess_Save(FrzCtnAddDefectsProcess obj);
    }
}
