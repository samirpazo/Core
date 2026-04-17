using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain;
using SunExpert.Helper.Plugin;

namespace SunExpert.FreshProduction.ServiceInterface
{
    public partial interface IFreshProductionService
    {

        #region Temperature Pallet - Paginado
        DataTableAdapter PrfTemperaturePallet_P(DataTableRequest dt);
        #endregion

        #region Temperature Pallet - Save
        PrfTemperaturePalletPulpe PrfTemperaturePallet_I(PrfTemperaturePalletPulpe obj);
        #endregion

        #region Temperature Pallet Environment - Save
        PrfTemperaturePalletEnvironment PrfTemperaturePalletEnvironment_I(PrfTemperaturePalletEnvironment obj);
        #endregion

        #region Listar temperaturas por camara
        List<PrfTemperaturePalletEnvironmentCE> PrfCoolingChamberTempEnvironment_L(PrfTemperaturePalletEnvironmentCE obj);
        #endregion


        #region Listar temperaturas por camara
        List<PrfTemperaturePalletPulpeCE> PrfCoolingChamberTempPulpe_L(PrfTemperaturePalletPulpeCE obj);
        #endregion

    }
}
