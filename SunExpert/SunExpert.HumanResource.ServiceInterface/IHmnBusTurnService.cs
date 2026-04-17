using SunExpert.HumanResource.Domain.Customize;
using SunExpert.HumanResource.Domain.Entity;

namespace SunExpert.HumanResource.ServiceInterface
{
    public partial interface IHumanResourceService
    {
        #region Insertar un turno de bus - cuando inicie o termine
        HmnBusTurn HmnBusTurn_Save(HmnBusTurn obj);
        #endregion


        #region Insertar un ingreso al bus
        HmnEntryPersonBus HmnEntryPersonBus_Save(HmnEntryPersonBus obj);
        #endregion


        #region Validar si hay un turno activo
        HmnBusTurnCE HmnBusTurn_Active(HmnBusTurnCE obj);
        #endregion


        #region Obtener cuantas personas van subiendo
        HmnBusTurnCE HmnEntryPersonBus_QuantityByTurnActive(HmnBusTurnCE obj);
        #endregion
    }
}
