using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionRepository
    {

        public DataTableAdapter PrfChamberRows_P(DataTableRequest dt)
        {
            return _DbContext.PrfChamberRows_P(dt);
        }

        public List<PrfChamberRows> PrfChamberRows_L(PrfChamberRows filter)
        {
            return _DbContext.PrfChamberRows_L(filter);
        }
    }
}
