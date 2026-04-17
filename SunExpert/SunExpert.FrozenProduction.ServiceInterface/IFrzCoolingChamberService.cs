using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.FrozenProduction.Domain.Filter;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {
        FrzCoolingChamber FrzCoolingChamber_Save(FrzCoolingChamber obj);

        DataTableAdapter FrzCoolingChamber_P(DataTableRequest dr);

        List<FrzCoolingChamberCE> FrzCoolingChamber_L(FrzCoolingChamberFilter obj);
    }
}
