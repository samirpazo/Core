using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;

namespace SunExpert.FrozenProduction.RepositoryInterface.Repository
{
    public partial interface IFrozenProductionRepository
    {
        FrzChamberPrePackingCE FrzChamberPicking_GetDetailList(FrzChamberPrePackingCE obj);
        List<FrzChamberIncomePalletDetailCE> FrzChamberPicking_GetDispatched(FrzChamberIncomePalletCE obj);
    }
}
