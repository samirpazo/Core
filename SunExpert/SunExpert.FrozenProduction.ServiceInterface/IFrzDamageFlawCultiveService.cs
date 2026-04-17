using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {
        FrzDamageFlawCultive FrzDamageFlawCultive_Save(FrzDamageFlawCultive obj);

        DataTableAdapter FrzDamageFlawCultive_P(DataTableRequest dr);
        List<FrzDamageFlawCultiveCE> FrzDamageFlawCultive_L(FrzDamageFlawCultiveCE dt);
    }
}
