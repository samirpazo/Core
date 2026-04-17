using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {
        public DataTableAdapter FrzDamageFlawCultive_P(DataTableRequest dt)
        {
            return _DbContext.FrzDamageFlawCultive_P(dt);
        }

        public List<FrzDamageFlawCultiveCE> FrzDamageFlawCultive_L(FrzDamageFlawCultiveCE dt)
        {
            return _DbContext.FrzDamageFlawCultive_L(dt);
        }
    }
}
