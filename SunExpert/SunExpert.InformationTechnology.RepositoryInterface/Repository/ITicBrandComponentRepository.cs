using System.Collections.Generic;
using SunExpert.Helper.Plugin;
using SunExpert.InformationTechnology.Domain.Customize;
using SunExpert.InformationTechnology.Domain.Filter;

namespace SunExpert.InformationTechnology.RepositoryInterface.Repository
{
    public partial interface IInformationTechnologyRepository
    {
        #region Paginacion
        DataTableAdapter TicBrandComponent_P(DataTableRequest dt);
        #endregion

        #region Listar y buscar
        List<TicBrandComponentCE> TicBrandComponent_L(TicBrandComponentFilter fil);
        #endregion

    }
}
