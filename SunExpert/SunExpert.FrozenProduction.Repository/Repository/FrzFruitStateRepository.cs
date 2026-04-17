using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {
        public DataTableAdapter FrzFruitState_P(DataTableRequest dt)
        {
            return _DbContext.FrzFruitState_P(dt);
        }

        public List<FrzFruitStateCE> FrzFruitState_L(int TypeCultive)
        {
            return _DbContext.FrzFruitState_L(TypeCultive);
        }


    }
}
