using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FreshProduction.ServiceInterface
{
    public partial interface IFreshProductionService
    {
        DataTableAdapter PrfTurn_P(DataTableRequest dr);
        void PrfTurn_Save(PrfTurn obj);
        List<PrfTurnCE> turnexist_List(int typearea);
        PrfTurnCE TurnProdutivity_ReceptionFresh(PrfTurnCE obj);


        #region Turn - Listar todos los Turnos activos
        List<PrfTurnInProcessCE> PrfTurnInProcess_L(byte TypeShip, byte? TypeArea);
        #endregion

        List<PrfTurnCE> FrzCtnActiveTurn(PrfTurnCE obj);

        List<PrfTurnCE> PrfCtnActiveTurn(PrfTurnCE obj);
    }
}