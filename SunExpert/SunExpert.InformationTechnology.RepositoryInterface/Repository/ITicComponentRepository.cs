using SunExpert.Helper.Plugin;
using SunExpert.InformationTechnology.Domain.Customize;
using SunExpert.InformationTechnology.Domain.Filter;
using System.Collections.Generic;

namespace SunExpert.InformationTechnology.RepositoryInterface.Repository
{
    public partial interface IInformationTechnologyRepository
    {

        #region Paginacion
        DataTableAdapter TicComponent_P(DataTableRequest obj);
        #endregion


        #region Listar y buscar
        List<TicComponentCE> TicComponent_L(TicComponentFilter fil);
        #endregion

    }
}
