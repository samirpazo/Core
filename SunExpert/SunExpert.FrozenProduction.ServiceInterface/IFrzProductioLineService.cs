using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {
        DataTableAdapter FrzProductionLine_P(DataTableRequest dr);
        List<FrzProductionLine> FrzProductionLine_L();

        FrzProductionLine FrzProductionLine_Save(FrzProductionLine obj);

        List<FrzProductionLine> Gettypecultive_L(FrzProductionLine obj);

    }
}
