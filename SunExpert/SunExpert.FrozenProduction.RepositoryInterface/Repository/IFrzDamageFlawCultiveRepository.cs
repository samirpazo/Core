using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.RepositoryInterface.Repository
{
    public partial interface IFrozenProductionRepository
    {

        DataTableAdapter FrzDamageFlawCultive_P(DataTableRequest dt);
        List<FrzDamageFlawCultiveCE> FrzDamageFlawCultive_L(FrzDamageFlawCultiveCE dt);

    }
}
