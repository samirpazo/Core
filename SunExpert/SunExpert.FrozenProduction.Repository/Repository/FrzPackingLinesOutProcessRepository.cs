using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {
        public List<FrzPackingLinesOutProcessCE> FrzPackingLinesOutFree_L(FrzPackingLinesOutProcessCE obj)
        {
            return _DbContext.FrzPackingLinesOutFree_L(obj);
        }


        /* public List<FrzPackingLinesOutProcessCE> FrzPackingLinesOutAll_L(FrzPackingLinesOutProcessCE obj)
         {
             return _DbContext.FrzPackingLinesOutAll_L(obj);
         }*/





    }
}
