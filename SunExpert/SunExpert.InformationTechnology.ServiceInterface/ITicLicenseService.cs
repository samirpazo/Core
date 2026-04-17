using SunExpert.Helper.Plugin;
using SunExpert.InformationTechnology.Domain.Entity;

namespace SunExpert.InformationTechnology.ServiceInterface
{
    public partial interface IInformationTechnologyService
    {

        #region Paginacion
        DataTableAdapter TicLicense_P(DataTableRequest obj);
        #endregion


        #region Guardar
        TicLicense TicLicense_Save(TicLicense obj);
        #endregion

    }
}
