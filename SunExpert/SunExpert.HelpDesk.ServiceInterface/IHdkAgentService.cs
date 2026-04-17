using System.Collections.Generic;
using SunExpert.HelpDesk.Domain.Customize;
using SunExpert.HelpDesk.Domain.Entity;
using SunExpert.HelpDesk.Domain.Filter;
using SunExpert.Helper.Plugin;

namespace SunExpert.HelpDesk.ServiceInterface
{
    public partial interface IHelpDeskService
    {

        #region Paginacion
        DataTableAdapter HdkAgent_P(DataTableRequest dt);
        #endregion

        #region Listar
        List<HdkAgentCE> HdkAgent_List(HdkAgentFilter obj);
        #endregion

        #region Guardar
        HdkAgent HdkAgent_Save(HdkAgent obj);
        #endregion

    }
}
