using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain;
using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.RepositoryInterface.Repository
{
    public partial interface IFreshProductionRepository
    {

        #region Temperature Pallet - Paginado
        DataTableAdapter PrfTemperaturePallet_P(DataTableRequest dt);
        #endregion

        #region Listar temperaturas por camara
        List<PrfTemperaturePalletEnvironmentCE> PrfCoolingChamberTempEnvironment_L(PrfTemperaturePalletEnvironmentCE obj);
        #endregion


        #region Listar temperaturas por camara
        List<PrfTemperaturePalletPulpeCE> PrfCoolingChamberTempPulpe_L(PrfTemperaturePalletPulpeCE obj);
        #endregion


    }

}
