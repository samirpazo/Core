using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain;
using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionRepository
    {
        #region Temperature Pallet - Paginated
        public DataTableAdapter PrfTemperaturePallet_P(DataTableRequest dt)
        {
            return _DbContext.PrfTemperaturePallet_P(dt);
        }
        #endregion


        #region Listar temperaturas por camara
        public List<PrfTemperaturePalletEnvironmentCE> PrfCoolingChamberTempEnvironment_L(PrfTemperaturePalletEnvironmentCE obj)
        {
            return _DbContext.PrfCoolingChamberTempEnvironment_L(obj);
        }
        #endregion


        #region Listar temperaturas de pulpa por camara
        public List<PrfTemperaturePalletPulpeCE> PrfCoolingChamberTempPulpe_L(PrfTemperaturePalletPulpeCE obj)
        {
            return _DbContext.PrfCoolingChamberTempPulpe_L(obj);
        }
        #endregion


    }
}
