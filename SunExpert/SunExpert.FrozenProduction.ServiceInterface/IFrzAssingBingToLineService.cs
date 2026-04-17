using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {
        List<FrzPackingLinesOutProcessCE> getLinesOutProcces(FrzPackingLinesOutProcessCE obj);
        FrzAssingBingToLineOutProcess FrzAssingBingToLine_save(FrzAssingBingToLineOutProcess obj);
        DataTableAdapter FrzAssingBingToLine_P(DataTableRequest dr);

    }
}
