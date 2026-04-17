using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.RepositoryInterface.Repository
{
    //public interface IPrfChamberRowsRepository  
    public partial interface IFreshProductionRepository
    {
        DataTableAdapter PrfChamberRows_P(DataTableRequest dt);
        List<PrfChamberRows> PrfChamberRows_L(PrfChamberRows filter);
    }
}
