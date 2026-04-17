using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {
        DataTableAdapter FrzTemperatureHoursEthylene_P(DataTableRequest dr);
        List<FrzTemperatureHoursEthylene> FrzTemperatureHoursEthylene_L(FrzTemperatureHoursEthylene obj);

        FrzTemperatureHoursEthylene FrzTemperatureHoursEthylene_Save(FrzTemperatureHoursEthylene obj);
    }
}
