using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {
        public DataTableAdapter FrzCustomersMaturation_P(DataTableRequest dt)
        {
            return _DbContext.FrzCustomersMaturation_P(dt);
        }

        public List<FrzCustomersMaturationCE> FrzCustomersMaturation_L(FrzCustomersMaturationCE obj)
        {
            return _DbContext.FrzCustomersMaturation_L(obj);
        }

        public List<FrzCustomersMaturationCE> ListClientMaturation(int SpvId, string Search)
        {
            return _DbContext.ListClientMaturation(SpvId, Search);
        }
    }
}
