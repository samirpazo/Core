using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.RepositoryInterface.Repository
{
    public partial interface IFrozenProductionRepository
    {
        DataTableAdapter FrzProductionLine_P(DataTableRequest dt);
        List<FrzProductionLine> FrzProductionLine_L();
        List<FrzProductionLine> Gettypecultive_L(FrzProductionLine obj);

    }
}
