using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {
        public DataTableAdapter FrzProductionLine_P(DataTableRequest dt)
        {
            return _DbContext.FrzProductionLine_P(dt);
        }

        public List<FrzProductionLine> FrzProductionLine_L()
        {
            return _DbContext.FrzProductionLine_L();
        }

        public List<FrzProductionLine> Gettypecultive_L(FrzProductionLine obj)
        {
            return _DbContext.Gettypecultive_L(obj);
        }
    }
}
