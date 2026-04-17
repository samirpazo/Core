using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.RepositoryInterface.Repository
{
    public partial interface IFrozenProductionRepository
    {
        int FrzIncomePalletObservedChamber_I(FrzIncomePalletObservedChamberCE obj);

        DataTableAdapter FrzIncomePalletObservedChamber_P(DataTableRequest dr);

        int FrzIncomePalletObservedChamber_U(FrzIncomePalletObservedChamberCE obj);
        FrzIncomePalletObservedChamberCE FrzIncomePalletObservedChamber_Edit(FrzIncomePalletObservedChamberCE obj);
    }
}
