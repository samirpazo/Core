using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {
        FrzSubGroup FrzSubGroup_Save(FrzSubGroup fas);
        DataTableAdapter FrzSubGroup_P(DataTableRequest dr);
        List<FrzSubGroupCE> FrzSubGroup_List(FrzSubGroup dr);
    }
}
