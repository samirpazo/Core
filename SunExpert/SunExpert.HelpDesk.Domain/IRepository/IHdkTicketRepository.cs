using System.Collections.Generic;
using SunExpert.HelpDesk.Domain.Customize;
using SunExpert.HelpDesk.Domain.Filter;

namespace SunExpert.HelpDesk.Domain.IRepository
{
    public partial interface IHelpDeskRepository
    {
        #region Listar
        List<HdkTicketCE> HdkTicket_List(HdkTicketFilter obj);
        #endregion

        #region Obtener lista de estados en espera, pendiente, desarrollo y pruebas
        List<HdkStagesKambaCE> HdkStageKamba_List(HdkTicketFilter obj);
        #endregion

    }
}
