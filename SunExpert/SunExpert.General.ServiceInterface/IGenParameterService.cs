using System.Collections.Generic;
using SunExpert.General.Domain;
using SunExpert.Helper.Plugin;

namespace SunExpert.General.ServiceInterface
{
    public partial interface IGeneralService
    {
        DataTableAdapter GenParameterByPagination(DataTableRequest dt);
        GenParameter GenParameterInsert(GenParameter prm, int usrCreate);
        GenParameter GenParameterUpdate(GenParameter prm, int usrUpdate);

        GenParameterCE GenParameter_Search(GenParameterFilter obj);

        #region Obtener parametros en lista por nombre
        List<GenParameterCE> GenParameter_SearchList(string parameters);
        #endregion

        List<GenParameterCE> GenParameter_Listoptions(GenParameterCE obj);

        byte[] ConvertToPdf(string sourcePath);

    }
}
