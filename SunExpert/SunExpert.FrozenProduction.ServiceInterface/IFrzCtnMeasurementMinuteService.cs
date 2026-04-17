using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {
        int FrzCtnMeasurementMinute_I(FrzCtnMeasurementMinuteCE obj);
        List<FrzCtnMeasurementMinuteCE> FrzCtnMeasurementMinute_P(FrzCtnMeasurementMinuteCE obj);
        int FrzCtnMeasurementMinute_U(FrzCtnMeasurementMinuteCE obj);
    }
}
