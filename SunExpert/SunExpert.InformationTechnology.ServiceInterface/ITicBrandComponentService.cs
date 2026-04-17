using System.Collections.Generic;
using SunExpert.Helper.Plugin;
using SunExpert.InformationTechnology.Domain.Customize;
using SunExpert.InformationTechnology.Domain.Entity;
using SunExpert.InformationTechnology.Domain.Filter;

namespace SunExpert.InformationTechnology.ServiceInterface
{
    public partial interface IInformationTechnologyService
    {

        #region Paginacion
        DataTableAdapter TicBrandComponent_P(DataTableRequest obj);
        #endregion


        #region Guardar
        TicBrandComponent TicBrandComponent_Save(TicBrandComponent obj);
        #endregion

        #region Listar y buscar
        List<TicBrandComponentCE> TicBrandComponent_L(TicBrandComponentFilter fil);
        #endregion

    }
}
