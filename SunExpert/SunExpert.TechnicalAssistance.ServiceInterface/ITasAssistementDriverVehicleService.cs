using System.Collections.Generic;
using SunExpert.TechnicalAssistance.Domain;

namespace SunExpert.TechnicalAssistance.ServiceInterface
{
    public partial interface ITechnicalAssistanceService
    {

        #region Assignement Vehicle - Driver - Listar vehiculos segun configuracion
        List<TasAssignementVehicleCE> TasAssignementDriverVehicle_L();
        #endregion
    }
}
