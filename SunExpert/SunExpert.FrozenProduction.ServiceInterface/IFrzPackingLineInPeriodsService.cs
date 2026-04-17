using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {
        DataTableAdapter FrzPackingLineInPeriods_P(DataTableRequest dr);
        FrzPackingLineInPeriods FrzPackingLineInPeriods_Save(FrzPackingLineInPeriods fas);
        List<FrzPackingLineInPeriodsCE> FrzPackingLineInPeriods_L(FrzPackingLineInPeriods obj);
        List<FrzCtnLinesProcessCE> getConditioningPeriods(FrzPackingLineInPeriods obj);
    }
}
