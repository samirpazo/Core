using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.RepositoryInterface.Repository
{
    public partial interface IFrozenProductionRepository
    {
        DataTableAdapter FrzLotUnderObservation_P(DataTableRequest dt);

        FrzLotUnderObservationCE FrzLotUnderObservation_U(FrzLotUnderObservationCE obj);

    }
}
