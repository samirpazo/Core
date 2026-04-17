using Sunexpert.FreshProduction.Domain;
using Sunexpert.FreshProduction.Domain.Entity;
using System.Collections.Generic;

namespace Sunexpert.FreshProduction.RepositoryInterface.Repository
{
    public partial interface IFreshProductionRepository
    {
        List<PrfClosePallet> PrfClosePallet_L(PrfClosePalletFilter obj);
    }
}
