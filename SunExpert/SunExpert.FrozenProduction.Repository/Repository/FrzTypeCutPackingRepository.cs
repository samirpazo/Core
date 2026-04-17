using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {
        public DataTableAdapter FrzTypeCutPacking_P(DataTableRequest obj)
        {
            return _DbContext.FrzTypeCutPacking_P(obj);
        }

        public List<FrzTypeCutPackingCE> FrzTypeCutPacking_L(FrzTypeCutPacking obj)
        {
            return _DbContext.FrzTypeCutPacking_L(obj);
        }
    }
}
