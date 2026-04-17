using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.RepositoryInterface.Repository
{
    public partial interface IFrozenProductionRepository
    {
        List<FrzPackingLinesOutProcessCE> getLinesOutProcces(FrzPackingLinesOutProcessCE obj);
        DataTableAdapter FrzAssingBingToLine_P(DataTableRequest dr);
    }
}
