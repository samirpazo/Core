using System.Collections.Generic;
using SunExpert.HelpDesk.Domain.Customize;
using SunExpert.HelpDesk.Domain.Filter;
using SunExpert.Helper.Plugin;

namespace SunExpert.HelpDesk.Repository
{
    public partial class HelpDeskRepository
    {
        #region Paginacion
        public DataTableAdapter HdkHelpSubject_P(DataTableRequest dt)
        {
            return _DbContext.HdkHelpSubject_P(dt);
        }
        #endregion

        #region Listar
        public List<HdkHelpSubjectCE> HdkHelpSubject_List(HdkHelpSubjectFilter dt)
        {
            return _DbContext.HdkHelpSubject_List(dt);
        }
        #endregion

    }
}
