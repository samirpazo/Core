using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {
        List<FrzChamberPrePackingCE> FrzChamberPrePacking_Dispatch(FrzChamberPrePackingCE fas);

        int FrzChamberDispatchByPicking_I(FrzChamberDispatchPickingCE obj);
        //int FrzChamberDispatchByPicking_I_CB(FrzChamberDispatchPickingCE obj);
    }
}
