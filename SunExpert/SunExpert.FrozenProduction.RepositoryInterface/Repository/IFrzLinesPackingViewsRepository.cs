using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;

namespace SunExpert.FrozenProduction.RepositoryInterface.Repository
{
    public partial interface IFrozenProductionRepository
    {
        List<FrzPackingLinesOutProcessCE> FrzPackingLines_L(FrzPackingLinesOutProcessCE obj);

        FrzPackingLinesOutProcessCE FrzProductionLineInitial(FrzPackingLinesOutProcessCE obj);

        FrzPackingLinesOutProcessCE FrzPackingLineProcessEnd(FrzPackingLinesOutProcessCE obj);

        FrzPackingLinesOutProcessCE FrzPackingLineEnd_L(FrzPackingLinesOutProcessCE obj);

        List<FrzPackingSealersBagProccessCE> Returnbagsprocess(FrzPackingSealersBagProccessCE obj);
        List<FrzPackingSealersBagProccessLCE> getSealersByLineOutProcess_L(FrzPackingSealersBagProccessLCE obj);
        List<FrzPackingSealersBagProccessCE> FrzPackingLinesOutByID_L(FrzPackingSealersBagProccessCE obj);
    }
}
