using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {
        int FrzIncomePalletObservedChamber_I(List<FrzIncomePalletObservedChamberCE> obj);
        DataTableAdapter FrzIncomePalletObservedChamber_P(DataTableRequest dr);
        int FrzIncomePalletObservedChamber_U(FrzIncomePalletObservedChamberCE obj);

        FrzIncomePalletObservedChamberCE FrzIncomePalletObservedChamber_Edit(FrzIncomePalletObservedChamberCE obj);

    }
}
