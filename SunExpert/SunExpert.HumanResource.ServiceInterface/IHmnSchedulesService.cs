using System.Collections.Generic;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.HumanResource.Domain.Entity;

namespace SunExpert.HumanResource.ServiceInterface
{
    public partial interface IHumanResourceService
    {
        #region Paginacion
        DataTableAdapter HmnSchedules_P(DataTableRequest obj);
        #endregion

        #region Guardar
        HmnSchedules HmnSchedules_S(HmnSchedules obj);
        #endregion

        #region Listar
        List<HmnSchedules> HmnSchedules_L();
        #endregion

        #region
        HmnSchedulesDetail HmnSchedules_saveDetailsByID(HmnSchedulesDetail obj);
        #endregion

        #region obtener detalles por ID
        List<HmnScheduleDetailCE> HmnSchedules_getDetailsByID(int SdsID);
        #endregion

        #region Eliminar Detalle por ID
        bool HmnSchedules_deleteDetailByID(int SddID,int requestID);
        #endregion
    }
}
