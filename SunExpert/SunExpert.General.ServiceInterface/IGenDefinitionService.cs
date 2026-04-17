using System.Collections.Generic;
using SunExpert.General.Domain;
using SunExpert.Helper.Plugin;


namespace SunExpert.General.ServiceInterface
{
    public partial interface IGeneralService
    {
        #region Definition
        DataTableAdapter GenDefinitionByPagination(DataTableRequest dt);
        List<GenDefinition> GenDefinitionList();
        GenDefinition GenDefinitionInsert(GenDefinition def, int usrCreate);
        GenDefinition GenDefinitionUpdate(GenDefinition def, int usrUpdate);
        #endregion

        #region DefinitionDetail
        DataTableAdapter GenDefinitionDetailByPagination(DataTableRequest dt, GenDefinitionDetailCE ded);
        GenDefinitionDetail GenDefinitionDetailInsert(GenDefinitionDetail ded, int usrCreate);
        GenDefinitionDetail GenDefinitionDetailUpdate(GenDefinitionDetail ded, int usrUpdate);
        #endregion
    }
}
