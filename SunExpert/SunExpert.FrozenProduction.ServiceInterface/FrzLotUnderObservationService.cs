using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {
        DataTableAdapter FrzLotUnderObservation_P(DataTableRequest dr);

        FrzLotUnderObservationCE FrzLotUnderObservation_U(FrzLotUnderObservationCE obj);
    }
}
