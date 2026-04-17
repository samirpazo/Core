using SunExpert.Helper.Plugin;
using SunExpert.InformationTechnology.Domain.Entity;

namespace SunExpert.InformationTechnology.ServiceInterface
{
    public partial interface IInformationTechnologyService
    {
        #region Paginacion
        DataTableAdapter TicTaskProyect_P(DataTableRequest obj, int requestID);
        #endregion

        #region Guardar
        TicTaskProyect TicTaskProyect_Save(TicTaskProyect obj);
        #endregion
    }
}
