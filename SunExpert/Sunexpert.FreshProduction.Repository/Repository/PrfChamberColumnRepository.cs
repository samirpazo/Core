using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.Repository
{
    //internal class PrfChamberColumnRepository
    public partial class FreshProductionRepository
    {

        public DataTableAdapter PrfChamberColumn_P(DataTableRequest dt)
        {
            return _DbContext.PrfChamberColumn_P(dt);
        }

        public List<PrfChamberColumn> PrfChamberColumn_L(PrfChamberColumn filter)
        {
            return _DbContext.PrfChamberColumn_L(filter);
        }
    }
}
