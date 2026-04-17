using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {
        FrzCalifornian FrzCalifornian_Save(FrzCalifornian obj);

        DataTableAdapter FrzCalifornian_P(DataTableRequest dr);
    }
}
