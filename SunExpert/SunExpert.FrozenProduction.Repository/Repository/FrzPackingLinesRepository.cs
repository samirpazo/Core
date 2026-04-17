using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {
        public DataTableAdapter FrzPackingLines_P(DataTableRequest dt)
        {
            return _DbContext.FrzPackingLines_P(dt);
        }

        public List<FrzPackingLinesCE> FrzPackingLines_L(FrzPackingLines fas)
        {
            return _DbContext.FrzPackingLines_L(fas);
        }

        public List<FrzPackingLinesCE> FrzPackingLines_L_Active(FrzPackingLines fas)
        {
            return _DbContext.FrzPackingLines_L_Active(fas);
        }
    }
}
