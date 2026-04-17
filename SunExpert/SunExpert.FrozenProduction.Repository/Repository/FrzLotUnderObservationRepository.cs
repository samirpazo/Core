using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {
        public DataTableAdapter FrzLotUnderObservation_P(DataTableRequest dr)
        {
            return _DbContext.FrzLotUnderObservation_P(dr);
        }

        public FrzLotUnderObservationCE FrzLotUnderObservation_U(FrzLotUnderObservationCE obj)
        {
            return _DbContext.FrzLotUnderObservation_U(obj);
        }
    }
}
