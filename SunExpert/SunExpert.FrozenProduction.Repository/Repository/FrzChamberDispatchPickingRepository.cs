using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {
        public List<FrzChamberPrePackingCE> FrzChamberPrePacking_Dispatch(FrzChamberPrePackingCE obj)
        {
            return _DbContext.FrzChamberPrePacking_Dispatch(obj);
        }
        public int FrzChamberDispatchByPicking_I(int CpdID, FrzChamberDispatchPickingCE obj)
        {
            return _DbContext.FrzChamberDispatchByPicking_I(CpdID, obj);
        }
        //public int FrzChamberDispatchByPicking_I_CB(FrzChamberDispatchPickingCE obj)
        //{
        //    return _DbContext.FrzChamberDispatchByPicking_I_CB(obj);
        //}

    }
}
