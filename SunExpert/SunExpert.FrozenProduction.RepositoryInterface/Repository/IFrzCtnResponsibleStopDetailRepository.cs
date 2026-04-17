using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;

namespace SunExpert.FrozenProduction.RepositoryInterface.Repository
{
    public partial interface IFrozenProductionRepository
    {
        List<FrzCtnResponsibleStopDetailCE> FrzCtnResponsibleStopDetail_P(FrzCtnResponsibleStopDetailCE obj);




    }
}
