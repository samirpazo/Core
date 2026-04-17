using SunExpert.Helper.Plugin;
using SunExpert.InformationTechnology.Domain.Entity;

namespace SunExpert.InformationTechnology.ServiceInterface
{
    public partial interface IInformationTechnologyService
    {

        #region Paginacion
        DataTableAdapter TaskProyectTarget_P(DataTableRequest obj);
        #endregion
        #region Guardar
        TictaskProyectTarget TaskProyectTarget_Save(TictaskProyectTarget obj);
        #endregion
    }
}
