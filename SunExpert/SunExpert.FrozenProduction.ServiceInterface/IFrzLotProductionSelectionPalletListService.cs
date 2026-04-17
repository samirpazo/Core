using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {
        int FrzLotProductionSelectionPalletList_Save(List<FrzLotProductionSelectionPallet> list);
    }
}
