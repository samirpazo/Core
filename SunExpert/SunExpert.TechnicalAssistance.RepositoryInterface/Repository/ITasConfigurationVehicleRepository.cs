using System.Collections.Generic;
using SunExpert.TechnicalAssistance.Domain;

namespace SunExpert.TechnicalAssistance.RepositoryInterface
{
    public partial interface ITechnicalAssistanceRepository
    {

        #region Config Vehicle - Listar todos los vehiculos tipo camion
        List<TasVehicleCE> TasConfigurationVehicle_L();
        #endregion
    }
}
