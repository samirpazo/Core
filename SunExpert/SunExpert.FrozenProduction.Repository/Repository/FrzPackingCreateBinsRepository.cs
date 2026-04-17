using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {
        public int FrzPackingCreateBins_I(FrzPackingCreateBinsCE obj)
        {
            return _DbContext.FrzPackingCreateBins_I(obj);
        }

        public List<FrzPackingCreateBinsCE> FrzPackingCreateBins_L(FrzPackingCreateBinsCE obj)
        {
            return _DbContext.FrzPackingCreateBins_L(obj);
        }

        public int FrzPackingAssembleBins_I(FrzPackingCreateBinsCE obj)
        {
            return _DbContext.FrzPackingAssembleBins_I(obj);
        }
        public List<FrzPackingCreateBinsCE> FrzPackingAssembleBins_P(FrzPackingCreateBinsCE obj)
        {
            return _DbContext.FrzPackingAssembleBins_P(obj);
        }

        public int FrzPackingAssembleBins_U(FrzPackingCreateBinsCE obj)
        {
            return _DbContext.FrzPackingAssembleBins_U(obj);
        }
        public int FrzPackingAssingBingToTable_AssignBins(FrzPackingCreateBinsCE obj)
        {
            return _DbContext.FrzPackingAssingBingToTable_AssignBins(obj);
        }
        public int FrzPackingCreateBins_U(FrzPackingCreateBinsCE obj)
        {
            return _DbContext.FrzPackingCreateBins_U(obj);

        }
    }
}
