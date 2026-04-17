using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;

namespace SunExpert.FrozenProduction.RepositoryInterface.Repository
{
    public partial interface IFrozenProductionRepository
    {
        int FrzCtnMeasurementMinute_I(FrzCtnMeasurementMinuteCE obj);
        List<FrzCtnMeasurementMinuteCE> FrzCtnMeasurementMinute_P(FrzCtnMeasurementMinuteCE obj);
        int FrzCtnMeasurementMinute_U(FrzCtnMeasurementMinuteCE obj);
    }
}
