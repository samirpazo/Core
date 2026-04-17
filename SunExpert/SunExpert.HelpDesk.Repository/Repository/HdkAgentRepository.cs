using System.Collections.Generic;
using SunExpert.HelpDesk.Domain.Customize;
using SunExpert.HelpDesk.Domain.Filter;
using SunExpert.Helper.Plugin;

namespace SunExpert.HelpDesk.Repository
{
    public partial class HelpDeskRepository
    {
        #region Paginacion
        public DataTableAdapter HdkAgent_P(DataTableRequest dt)
        {
            return _DbContext.HdkAgent_P(dt);
        }
        #endregion

        #region Listar
        public List<HdkAgentCE> HdkAgent_List(HdkAgentFilter dt)
        {
            return _DbContext.HdkAgent_List(dt);
        }
        #endregion
    }
}
