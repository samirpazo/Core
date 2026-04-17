using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {

        public List<FrzCtnLinesProcessCutCE> FrzCtnOutputWeihgtConditioned(FrzCtnLinesProcessCutCE obj)
        {
            return _DbContext.FrzCtnOutputWeihgtConditioned(obj);
        }


        public int FrzCtnLinesProcessCut_Save(FrzCtnLinesProcessCutCE obj)
        {
            return _DbContext.FrzCtnLinesProcessCut_Save(obj);
        }

    }
}
