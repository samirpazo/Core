using SunExpert.Helper.Plugin;
using SunExpert.Utility.Domain.Entity;

namespace SunExpert.Utility.ServiceInterface
{
    public partial interface IUtilityService
    {
        #region Paginacion
        DataTableAdapter TltTaskProyect_P(DataTableRequest obj, int requestID);
        #endregion

        #region Guardar
        TltTaskProyect TltTaskProyect_Save(TltTaskProyect obj);
        #endregion
    }
}
