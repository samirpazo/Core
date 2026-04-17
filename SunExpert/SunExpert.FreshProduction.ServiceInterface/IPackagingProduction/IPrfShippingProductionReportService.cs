using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain;

namespace SunExpert.FreshProduction.ServiceInterface
{
    public partial interface IFreshProductionService
    {
        List<PrfShippingProductionReportCE> PrfShippingLineProductionReport_L(PrfShippingProductionReportCE obj);
    }
}
