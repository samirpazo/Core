using System.Collections.Generic;
using SunExpert.HelpDesk.Domain.Customize;
using SunExpert.HelpDesk.Domain.Filter;
using SunExpert.Helper.Plugin;

namespace SunExpert.HelpDesk.Domain.IRepository
{
    public partial interface IHelpDeskRepository
    {
        #region Paginacion
        DataTableAdapter HdkHelpSubject_P(DataTableRequest dt);
        #endregion

        #region Listar
        List<HdkHelpSubjectCE> HdkHelpSubject_List(HdkHelpSubjectFilter obj);
        #endregion

    }
}
