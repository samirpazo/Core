using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {
        public FrzChamberPrePackingCE FrzChamberPicking_GetDetailList(FrzChamberPrePackingCE obj)
        {
            return _DbContext.FrzChamberPicking_GetDetailList(obj);
        }

        public List<FrzChamberIncomePalletDetailCE> FrzChamberPicking_GetDispatched(FrzChamberIncomePalletCE obj)
        {
            return _DbContext.FrzChamberPicking_GetDispatched(obj);
        }
    }
}
