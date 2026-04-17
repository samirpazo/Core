using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;

namespace SunExpert.FrozenProduction.RepositoryInterface.Repository
{
    public partial interface IFrozenProductionRepository
    {

        List<FrzCtnLinesProcessCutCE> FrzCtnOutputWeihgtConditioned(FrzCtnLinesProcessCutCE obj);

        int FrzCtnLinesProcessCut_Save(FrzCtnLinesProcessCutCE obj);

    }
}
