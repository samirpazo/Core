using Sunexpert.FreshProduction.Domain.Customize;
using System.Collections.Generic;

namespace Sunexpert.FreshProduction.RepositoryInterface.Repository
{
    public partial interface IFreshProductionRepository
    {
        List<PrfCreateLayetteCE> listCaliber();
    }
}
