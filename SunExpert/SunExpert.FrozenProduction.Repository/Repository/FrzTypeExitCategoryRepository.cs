using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {
        public DataTableAdapter FrzTypeExitCategory_P(DataTableRequest dt)
        {
            return _DbContext.FrzTypeExitCategory_P(dt);
        }

        public List<FrzTypeExitCategoryCE> FrzProductionCategoryID_L(FrzTypeExitCategoryCE obj)
        {
            return _DbContext.FrzProductionCategoryID_L(obj);
        }

        public List<FrzTypeExitCategoryCE> FrzProductionCategoryID_LExit(FrzTypeExitCategoryCE obj)
        {
            return _DbContext.FrzProductionCategoryID_LExit(obj);
        }

    }
}
