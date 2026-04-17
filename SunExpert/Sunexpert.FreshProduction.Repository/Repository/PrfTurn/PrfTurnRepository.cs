using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain.Customize;
using SunExpert.Helper.Plugin;


namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionRepository
    {

        public DataTableAdapter PrfTurn_P(DataTableRequest obj)
        {
            return _DbContext.PrfTurn_P(obj);
        }
        public PrfTurnCE TurnProdutivity_ReceptionFresh(PrfTurnCE obj)
        {
            return _DbContext.TurnProdutivity_ReceptionFresh(obj);
        }
        public List<PrfTurnCE> turnexist_List(int typearea)
        {
            return _DbContext.turnexist_List(typearea);
        }

        #region Turn - Listar todos los Turnos activos
        public List<PrfTurnInProcessCE> PrfTurnInProcess_L(byte TypeShip, byte? TypeArea)
        {
            return _DbContext.PrfTurnInProcess_L(TypeShip, TypeArea);
        }
        #endregion

        /* public List<PrfLayetteIncidenceCE> Layette_List()
         {
             return _DbContext.Layette_List();
         }

         public List<PrfLotProductionFilterCE> LotProduction_List(int status)
         {
             return _DbContext.LotProduction_List(status);
         }*/

        public List<PrfTurnCE> FrzCtnActiveTurn(PrfTurnCE obj)
        {
            return _DbContext.FrzCtnActiveTurn(obj);
        }

        public List<PrfTurnCE> PrfCtnActiveTurn(PrfTurnCE obj)
        {
            return _DbContext.PrfCtnActiveTurn(obj);
        }


    }
}

