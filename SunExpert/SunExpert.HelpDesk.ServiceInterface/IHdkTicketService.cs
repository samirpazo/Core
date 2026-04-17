using System.Collections.Generic;
using SunExpert.HelpDesk.Domain.Customize;
using SunExpert.HelpDesk.Domain.Entity;
using SunExpert.HelpDesk.Domain.Filter;


namespace SunExpert.HelpDesk.ServiceInterface
{
    public partial interface IHelpDeskService
    {
        #region Listar
        List<HdkTicketCE> HdkTicket_List(HdkTicketFilter obj);
        #endregion

        #region Guardar
        HdkTicket HdkTicket_Save(HdkTicket obj);
        #endregion

        #region Obtener lista de estados en espera, pendiente, desarrollo y pruebas
        List<HdkStagesKambaCE> HdkStageKamba_List(HdkTicketFilter obj);
        #endregion

    }
}
