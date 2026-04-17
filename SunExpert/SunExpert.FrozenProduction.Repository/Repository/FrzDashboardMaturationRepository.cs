using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Filter;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {
        #region Obtener el peso por tipo de seleccion flota - fondo
        public List<FrzLotProductionSelectionPalletSendPrintQrCE> FrzDashboardMaturation_WeightByTypeSelection(FrzLotProductionSelectionPalletSendFilter obj)
        {
            return _DbContext.FrzDashboardMaturation_WeightByTypeSelection(obj);
        }
        #endregion
    }
}
