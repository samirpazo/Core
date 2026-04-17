using System.Collections.Generic;
using SunExpert.TechnicalAssistance.Domain;

namespace SunExpert.TechnicalAssistance.RepositoryInterface
{
    public partial interface ITechnicalAssistanceRepository
    {

        #region Assignement Vehicle - Driver - Listar vehiculos segun configuracion
        List<TasAssignementVehicleCE> TasAssignementDriverVehicle_L();
        #endregion

    }
}
