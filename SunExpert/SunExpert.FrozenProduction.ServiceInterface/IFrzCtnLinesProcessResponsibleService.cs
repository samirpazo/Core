using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {
        FrzCtnLinesProcess FrzCtnLinesProcessResponsible_Save(FrzCtnLinesProcess obj);

        List<FrzCtnLinesProcessResponsibleDetailCE> FrzCtnLinesProcessResponsible_L(FrzCtnLinesProcessResponsibleDetailCE obj);
    }
}
