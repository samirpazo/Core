using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {
        DataTableAdapter FrzPackingLines_P(DataTableRequest dr);

        FrzPackingLines FrzPackingLines_Save(FrzPackingLines fas);

        List<FrzPackingLinesCE> FrzPackingLines_L(FrzPackingLines fas);
        List<FrzPackingLinesCE> FrzPackingLines_L_Active(FrzPackingLines fas);
    }
}
