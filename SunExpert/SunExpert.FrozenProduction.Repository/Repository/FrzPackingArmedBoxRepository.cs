using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {
        public List<FrzPackingArmedBoxCE> FrzPackingArmedBox_list(FrzPackingArmedBoxCE obj)
        {
            return _DbContext.FrzPackingArmedBox_list(obj);
        }

        public List<FrzPackingArmedBoxCE> FrzPackingArmedBox_ListPeriods(FrzPackingArmedBoxCE obj)
        {
            return _DbContext.FrzPackingArmedBox_ListPeriods(obj);
        }
    }
}
