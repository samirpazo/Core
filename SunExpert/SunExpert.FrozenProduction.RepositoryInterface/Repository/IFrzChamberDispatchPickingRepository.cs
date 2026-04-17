using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;

namespace SunExpert.FrozenProduction.RepositoryInterface.Repository
{
    public partial interface IFrozenProductionRepository
    {
        List<FrzChamberPrePackingCE> FrzChamberPrePacking_Dispatch(FrzChamberPrePackingCE obj);
        int FrzChamberDispatchByPicking_I(int CpdID, FrzChamberDispatchPickingCE obj);
        //int FrzChamberDispatchByPicking_I_CB(FrzChamberDispatchPickingCE obj);
    }
}
