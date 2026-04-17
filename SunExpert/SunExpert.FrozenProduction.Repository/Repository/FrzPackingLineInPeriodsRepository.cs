using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {
        public DataTableAdapter FrzPackingLineInPeriods_P(DataTableRequest dtr)
        {
            return _DbContext.FrzPackingLineInPeriods_P(dtr);
        }
        public List<FrzPackingLineInPeriodsCE> FrzPackingLineInPeriods_L(FrzPackingLineInPeriods obj)
        {
            return _DbContext.FrzPackingLineInPeriods_L(obj);
        }

        public List<FrzCtnLinesProcessCE> getConditioningPeriods(FrzPackingLineInPeriods obj)
        {
            return _DbContext.getConditioningPeriods(obj);
        }
    }
}
