using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {
        List<FrzChamberCustomerBrandDetailCE> FrzChamberCustomerBrandDetail_P(FrzChamberCustomerBrandDetailCE obj);
    }
}
