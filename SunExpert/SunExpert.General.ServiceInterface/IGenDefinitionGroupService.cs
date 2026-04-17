using System.Collections.Generic;
using SunExpert.General.Domain;
using SunExpert.Helper.Plugin;

namespace SunExpert.General.ServiceInterface
{
    public partial interface IGeneralService
    {
        #region GenDefinitionGroup
        DataTableAdapter GenDefinitionGroupByPagination(DataTableRequest dt);
        GenDefinitionGroup GenDefinitionGroupInsert(GenDefinitionGroup dgr, int usrCreate);
        GenDefinitionGroup GenDefinitionGroupUpdate(GenDefinitionGroup dgr, int usrUpdate);
        #endregion

        #region GenDefinitionGroupDetail
        GenDefinitionGroupDetail GenDefinitionGroupDetailInsert(GenDefinitionGroupDetail dgr, int usrCreate);
        GenDefinitionGroupDetail GenDefinitionGroupDetailUpdate(GenDefinitionGroupDetail dgr, int usrUpdate);
        List<GenDefinitionDetailCE> GenDefinitionDetailCEByGroup(GenDefinitionDetailCE obj);
        #endregion
    }
}
