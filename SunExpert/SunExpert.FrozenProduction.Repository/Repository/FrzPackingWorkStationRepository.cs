using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {
        public DataTableAdapter FrzPackingWorkStation_P(DataTableRequest dt)
        {
            return _DbContext.FrzPackingWorkStation_P(dt);
        }

        public List<FrzPackingWorkStationCE> FrzPackingWorkStation_L(FrzPackingWorkStation fas)
        {
            return _DbContext.FrzPackingWorkStation_L(fas);
        }
    }
}
