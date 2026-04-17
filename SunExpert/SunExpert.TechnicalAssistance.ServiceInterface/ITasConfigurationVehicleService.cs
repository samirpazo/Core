using System.Collections.Generic;
using SunExpert.TechnicalAssistance.Domain;

namespace SunExpert.TechnicalAssistance.ServiceInterface
{
    public partial interface ITechnicalAssistanceService
    {
        #region Config Vehicle - Listar todos los vehiculos tipo camion
        List<TasVehicleCE> TasConfigurationVehicle_L();
        #endregion
    }
}
