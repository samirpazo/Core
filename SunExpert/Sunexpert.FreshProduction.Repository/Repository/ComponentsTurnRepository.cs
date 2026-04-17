using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain.Customize;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionRepository
    {
        public List<PrfTurnCE> ListTurn()
        {
            return _DbContext.ListTurn();
        }
    }
}
