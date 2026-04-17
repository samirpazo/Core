using Sunexpert.FreshProduction.Domain.Entity;
using SunExpert.Helper.Plugin;
using System.Collections.Generic;

namespace Sunexpert.FreshProduction.RepositoryInterface.Repository
{
    //public class IPrfScaffoldRepository
    public partial interface IFreshProductionRepository
    {
        List<PrfScaffold> PrfScaffold_L();
        DataTableAdapter PrfScaffold_P(DataTableRequest dtr);
    }
}
