using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {
        public DataTableAdapter FrzTemperatureHoursEthylene_P(DataTableRequest dt)
        {
            return _DbContext.FrzTemperatureHoursEthylene_P(dt);
        }

        public List<FrzTemperatureHoursEthylene> FrzTemperatureHoursEthylene_L(FrzTemperatureHoursEthylene dt)
        {
            return _DbContext.FrzTemperatureHoursEthylene_L(dt);
        }
    }
}
