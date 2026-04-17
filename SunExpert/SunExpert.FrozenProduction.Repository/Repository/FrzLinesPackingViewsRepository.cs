using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {
        public List<FrzPackingLinesOutProcessCE> FrzPackingLines_L(FrzPackingLinesOutProcessCE obj)
        {
            return _DbContext.FrzPackingLines_L(obj);
        }


        public FrzPackingLinesOutProcessCE FrzProductionLineInitial(FrzPackingLinesOutProcessCE obj)
        {
            return _DbContext.FrzProductionLineInitial(obj);
        }

        public FrzPackingLinesOutProcessCE FrzPackingLineProcessEnd(FrzPackingLinesOutProcessCE obj)
        {
            return _DbContext.FrzPackingLineProcessEnd(obj);
        }

        public FrzPackingLinesOutProcessCE FrzPackingLineEnd_L(FrzPackingLinesOutProcessCE obj)
        {
            return _DbContext.FrzPackingLineEnd_L(obj);
        }

        public List<FrzPackingSealersBagProccessCE> Returnbagsprocess(FrzPackingSealersBagProccessCE obj)
        {
            return _DbContext.Returnbagsprocess(obj);
        }

        public List<FrzPackingSealersBagProccessLCE> getSealersByLineOutProcess_L(FrzPackingSealersBagProccessLCE obj)
        {
            return _DbContext.getSealersByLineOutProcess_L(obj);
        }
        public List<FrzPackingSealersBagProccessCE> FrzPackingLinesOutByID_L(FrzPackingSealersBagProccessCE obj)
        {
            return _DbContext.FrzPackingLinesOutByID_L(obj);
        }


    }
}
