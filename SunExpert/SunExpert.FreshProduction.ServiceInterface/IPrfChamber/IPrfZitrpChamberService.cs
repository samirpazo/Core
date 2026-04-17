using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain;

namespace SunExpert.FreshProduction.ServiceInterface
{
    public partial interface IFreshProductionService
    {
        #region Obtencion de temperaturas desde Zitrap
        List<PrfZitrapTemperatureCE> PrfZitrapTemperature_L(int ChaID);
        #endregion

        #region Obtencion de camaras desde Zitrap
        List<PrfZitrapChamberCE> PrfZitrapChamber_L();
        #endregion
    }
}
