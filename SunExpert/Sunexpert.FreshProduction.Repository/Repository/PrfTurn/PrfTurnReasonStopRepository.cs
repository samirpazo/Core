using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain.Customize.PrfTurn;
using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionRepository
    {
        public DataTableAdapter PrfTurnReasonStop_P(DataTableRequest obj)
        {
            return _DbContext.PrfTurnReasonStop_P(obj);
        }
        public List<PrfTurnReasonStopCE> PrfTurnReasonStop_L(int TypeArea, byte TypeShip)
        {
            return _DbContext.PrfTurnReasonStop_L(TypeArea, TypeShip);
        }
    }
}
