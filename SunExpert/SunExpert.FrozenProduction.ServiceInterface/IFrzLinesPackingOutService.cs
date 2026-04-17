using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {
        DataTableAdapter FrzLinesPackingOut_P(DataTableRequest dr);

        FrzLinesPackingOut FrzLinesPackingOut_Save(FrzLinesPackingOut obj);
        List<FrzLinesPackingOutCE> FrzLinesPackingOut_L(FrzLinesPackingOut fas);
    }
}
