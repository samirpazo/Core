using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.RepositoryInterface.Repository
{
    //internal interface IPrfChamberColumnRepository
    public partial interface IFreshProductionRepository
    {
        DataTableAdapter PrfChamberColumn_P(DataTableRequest dt);
        List<PrfChamberColumn> PrfChamberColumn_L(PrfChamberColumn filter);
    }
}
