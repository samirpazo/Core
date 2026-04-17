using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;

namespace SunExpert.FrozenProduction.RepositoryInterface.Repository
{
    public partial interface IFrozenProductionRepository
    {
        List<FrzPackingArmedBoxCE> FrzPackingArmedBox_list(FrzPackingArmedBoxCE obj);
        List<FrzPackingArmedBoxCE> FrzPackingArmedBox_ListPeriods(FrzPackingArmedBoxCE obj);
    }
}
