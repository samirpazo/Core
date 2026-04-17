using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.RepositoryInterface.Repository
{
    public partial interface IFrozenProductionRepository
    {

        DataTableAdapter FrzTemperatureHoursEthylene_P(DataTableRequest dt);

        List<FrzTemperatureHoursEthylene> FrzTemperatureHoursEthylene_L(FrzTemperatureHoursEthylene obj);

    }
}
