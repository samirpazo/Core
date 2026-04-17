using System.Collections.Generic;
using SunExpert.HelpDesk.Domain.Customize;
using SunExpert.HelpDesk.Domain.Filter;

namespace SunExpert.HelpDesk.Repository
{
    public partial class HelpDeskRepository
    {
        #region Listar por estado
        public List<HdkTicketCE> HdkTicket_List(HdkTicketFilter obj)
        {
            return _DbContext.HdkTicket_List(obj);
        }
        #endregion

        #region Obtener lista de estados en espera, pendiente, desarrollo y pruebas
        public List<HdkStagesKambaCE> HdkStageKamba_List(HdkTicketFilter obj)
        {
            return _DbContext.HdkStageKamba_List(obj);
        }
        #endregion

    }
}
