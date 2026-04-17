using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {
        public int FrzCtnMeasurementMinute_I(FrzCtnMeasurementMinuteCE obj)
        {
            return _DbContext.FrzCtnMeasurementMinute_I(obj);
        }

        public List<FrzCtnMeasurementMinuteCE> FrzCtnMeasurementMinute_P(FrzCtnMeasurementMinuteCE obj)
        {
            return _DbContext.FrzCtnMeasurementMinute_P(obj);
        }

        public int FrzCtnMeasurementMinute_U(FrzCtnMeasurementMinuteCE obj)
        {
            return _DbContext.FrzCtnMeasurementMinute_U(obj);
        }
    }
}
