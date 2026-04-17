using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {

        public DataTableAdapter FrzColorByCultive_P(DataTableRequest dt)
        {
            return _DbContext.FrzColorByCultive_P(dt);
        }

        public List<FrzColorByCultiveCE> FrzColorByCultive_L(FrzColorByCultiveCE obj)
        {
            return _DbContext.FrzColorByCultive_L(obj);
        }

    }
}
