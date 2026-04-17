using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {
        List<FrzPackingLinesProcessResponsible> FrzPackingLinesProcessResponsible_Save(List<FrzPackingLinesProcessResponsible> obj);

        List<FrzPackingLinesProcessResponsibleCE> FrzPackingLinesProcessResponsible_L(FrzPackingLinesProcessResponsible obj);
    }
}
