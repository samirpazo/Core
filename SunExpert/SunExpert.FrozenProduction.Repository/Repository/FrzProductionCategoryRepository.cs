using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {
        public DataTableAdapter FrzProductionCategory_P(DataTableRequest dt)
        {
            return _DbContext.FrzProductionCategory_P(dt);
        }

        public List<FrzTypeExitCategoryCE> FrzProductionCategory_L()
        {
            return _DbContext.FrzProductionCategory_L();
        }
    }
}
