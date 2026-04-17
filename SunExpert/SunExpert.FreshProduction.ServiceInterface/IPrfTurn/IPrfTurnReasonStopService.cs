using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain.Customize.PrfTurn;
using Sunexpert.FreshProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FreshProduction.ServiceInterface
{
    public partial interface IFreshProductionService
    {
        DataTableAdapter PrfTurnReasonStop_P(DataTableRequest dt);
        void PrfTurnReasonStop_Save(PrfTurnReasonStop dt);
        List<PrfTurnReasonStopCE> PrfTurnReasonStop_L(int TypeArea, byte TypeShip);
    }
}
