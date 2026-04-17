
using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain.Customize.PrfTurn;
using SunExpert.Framework.DataRepositoryInterface;
using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.RepositoryInterface.Repository
{
    public partial interface IFreshProductionRepository : IRepositoryDev
    {
        DataTableAdapter PrfTurnStop_P(DataTableRequest dr);
        List<PrfTurnReasonStopCE> PrfTurnReasonStop_L(int TypeArea, byte TypeShip);
    }
}
