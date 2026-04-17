using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain.Customize;
using SunExpert.Framework.DataRepositoryInterface;
using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.RepositoryInterface.Repository
{
    public partial interface IFreshProductionRepository : IRepositoryDev
    {
        DataTableAdapter PrfTurn_P(DataTableRequest dr);
        List<PrfTurnCE> turnexist_List(int typearea);
        PrfTurnCE TurnProdutivity_ReceptionFresh(PrfTurnCE OBJ);

        #region Turn - Listar todos los Turnos activos
        List<PrfTurnInProcessCE> PrfTurnInProcess_L(byte TypeShip, byte? TypeArea);
        #endregion


        List<PrfTurnCE> FrzCtnActiveTurn(PrfTurnCE obj);

        List<PrfTurnCE> PrfCtnActiveTurn(PrfTurnCE obj);
    }
}
