using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Filter;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {
        #region Obtener el peso por tipo de seleccion flota - fondo
        List<FrzLotProductionSelectionPalletSendPrintQrCE> FrzDashboardMaturation_WeightByTypeSelection(FrzLotProductionSelectionPalletSendFilter obj);
        #endregion
    }
}
