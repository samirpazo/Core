using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;

namespace SunExpert.FrozenProduction.RepositoryInterface.Repository
{
    public partial interface IFrozenProductionRepository
    {
        int FrzPackingCreateBins_I(FrzPackingCreateBinsCE obj);

        List<FrzPackingCreateBinsCE> FrzPackingCreateBins_L(FrzPackingCreateBinsCE obj);

        int FrzPackingAssembleBins_I(FrzPackingCreateBinsCE obj);

        List<FrzPackingCreateBinsCE> FrzPackingAssembleBins_P(FrzPackingCreateBinsCE obj);

        int FrzPackingAssembleBins_U(FrzPackingCreateBinsCE obj);

        int FrzPackingAssingBingToTable_AssignBins(FrzPackingCreateBinsCE obj);

        int FrzPackingCreateBins_U(FrzPackingCreateBinsCE obj);

    }
}
