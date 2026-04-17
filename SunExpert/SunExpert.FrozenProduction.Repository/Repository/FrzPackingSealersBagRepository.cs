using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {
        public DataTableAdapter FrzPackingSealersBag_P(DataTableRequest dt)
        {
            return _DbContext.FrzPackingSealersBag_P(dt);
        }

        public List<FrzPackingSealersBagCE> FrzPackingSealersBag_L(FrzPackingSealersBag fas)
        {
            return _DbContext.FrzPackingSealersBag_L(fas);
        }
    }
}
