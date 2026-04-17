using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain.Customize;

namespace SunExpert.FreshProduction.ServiceInterface
{
    public partial interface IFreshProductionService
    {
        List<PrfCreateLayetteCE> SelectPallet();
    }
}