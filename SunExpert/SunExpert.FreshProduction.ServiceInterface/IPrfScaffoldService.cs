using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FreshProduction.ServiceInterface
{
    //class IPrfScaffoldService
    public partial interface IFreshProductionService
    {
        List<PrfScaffold> PrfScaffold_L();
        DataTableAdapter PrfScaffold_P(DataTableRequest dtr);
        PrfScaffold PrfScaffold_S(PrfScaffold obj);
    }
}
