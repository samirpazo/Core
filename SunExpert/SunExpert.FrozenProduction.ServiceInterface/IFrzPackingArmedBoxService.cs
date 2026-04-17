using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {
        FrzPackingArmedBox FrzPackingArmedBox_Save(FrzPackingArmedBox obj);
        List<FrzPackingArmedBoxCE> FrzPackingArmedBox_list(FrzPackingArmedBoxCE obj);
        List<FrzPackingArmedBoxCE> FrzPackingArmedBox_ListPeriods(FrzPackingArmedBoxCE obj);
    }
}
