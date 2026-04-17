using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {
        public List<FrzPackingLinesOutProcessCE> getLinesOutProcces(FrzPackingLinesOutProcessCE obj)
        {
            return _DbContext.getLinesOutProcces(obj);
        }

        public DataTableAdapter FrzAssingBingToLine_P(DataTableRequest dr)
        {
            return _DbContext.FrzAssingBingToLine_P(dr);
        }
    }
}
