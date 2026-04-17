using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Filter;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.RepositoryInterface.Repository
{
    public partial interface IFrozenProductionRepository
    {
        DataTableAdapter FrzCoolingChamber_P(DataTableRequest dt);

        List<FrzCoolingChamberCE> FrzCoolingChamber_L(FrzCoolingChamberFilter obj);
    }
}
