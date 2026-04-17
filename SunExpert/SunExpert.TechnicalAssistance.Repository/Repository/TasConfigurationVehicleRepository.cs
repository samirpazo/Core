using System.Collections.Generic;
using SunExpert.TechnicalAssistance.Domain;

namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceRepository
    {

        #region Config Vehicle - Listar todos los vehiculos tipo camion
        public List<TasVehicleCE> TasConfigurationVehicle_L()
        {
            return _DbContext.TasConfigurationVehicle_L();
        }
        #endregion

    }
}
