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
        DataTableAdapter TicComponent_P(DataTableRequest dt);
        #endregion

        #region Guardar
        TicComponent TicComponent_Save(TicComponent obj);
        #endregion


        #region Listar y buscar
        List<TicComponentCE> TicComponent_L(TicComponentFilter obj);
        #endregion

        #region Guarda masivo
        bool TicComponentMassive_Save(List<TicComponent> list);
        #endregion

    }
}
