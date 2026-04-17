using System;
using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {
        Boolean FrzChamberPicking_Save(List<FrzChamberPrePackingDetail> obj);

        FrzChamberPrePackingCE FrzChamberPicking_GetDetailList(FrzChamberPrePackingCE obj);
        List<FrzChamberIncomePalletDetailCE> FrzChamberPicking_GetDispatched(FrzChamberIncomePalletCE obj);
    }
}
