using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {
        FrzTypeCutPacking FrzTypeCutPacking_Save(FrzTypeCutPacking obj);
        DataTableAdapter FrzTypeCutPacking_P(DataTableRequest dr);
        List<FrzTypeCutPackingCE> FrzTypeCutPacking_L(FrzTypeCutPacking dr);
    }
}
