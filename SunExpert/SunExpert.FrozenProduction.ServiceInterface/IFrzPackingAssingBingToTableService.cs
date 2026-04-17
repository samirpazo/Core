using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {
        DataTableAdapter FrzPackingAssingBingToTable_P(DataTableRequest dr);

        FrzPackingAssingBingToTable FrzPackingAssingBingToTable_Save(FrzPackingAssingBingToTable fas);
    }
}
