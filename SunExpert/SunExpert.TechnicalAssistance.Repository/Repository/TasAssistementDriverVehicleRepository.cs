using System.Collections.Generic;
using SunExpert.TechnicalAssistance.Domain;

namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceRepository
    {

        #region Assignement Vehicle - Driver - Listar vehiculos segun configuracion
        public List<TasAssignementVehicleCE> TasAssignementDriverVehicle_L()
        {
            return _DbContext.TasAssignementDriverVehicle_L();
        }
        #endregion

    }
}
