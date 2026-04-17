using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.RepositoryInterface.Repository
{
    public partial interface IFrozenProductionRepository
    {
        DataTableAdapter FrzPackingLineInPeriods_P(DataTableRequest dt);
        List<FrzPackingLineInPeriodsCE> FrzPackingLineInPeriods_L(FrzPackingLineInPeriods obj);
        List<FrzCtnLinesProcessCE> getConditioningPeriods(FrzPackingLineInPeriods obj);
    }
}
