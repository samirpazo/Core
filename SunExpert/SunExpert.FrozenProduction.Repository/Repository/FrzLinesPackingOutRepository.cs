using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {
        public DataTableAdapter FrzLinesPackingOut_P(DataTableRequest dt)
        {
            return _DbContext.FrzLinesPackingOut_P(dt);
        }

        public List<FrzLinesPackingOutCE> FrzLinesPackingOut_L(FrzLinesPackingOut fas)
        {
            return _DbContext.FrzLinesPackingOut_L(fas);
        }
    }
}
