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
        DataTableAdapter HdkHelpSubject_P(DataTableRequest dt);
        #endregion

        #region Listar
        List<HdkHelpSubjectCE> HdkHelpSubject_List(HdkHelpSubjectFilter obj);
        #endregion

        #region Guardar
        HdkHelpSubject HdkHelpSubject_Save(HdkHelpSubject obj);
        #endregion

    }
}
