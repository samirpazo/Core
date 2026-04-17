using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.Repository
{
    // class PrfScaffoldRepository
    public partial class FreshProductionRepository
    {
        public List<PrfScaffold> PrfScaffold_L()
        {
            return _DbContext.PrfScaffold_L();
        }
        public DataTableAdapter PrfScaffold_P(DataTableRequest dtr)
        {
            return _DbContext.PrfScaffold_P(dtr);
        }
    }
}
