using System;
using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Filter;
using SunExpert.FrozenProduction.RepositoryInterface.UoW;
using SunExpert.Logger;

namespace SunExpert.FrozenProduction.Service
{
    public partial class FrozenProductionService
    {
        #region Obtener el peso por tipo de seleccion flota - fondo
        public List<FrzLotProductionSelectionPalletSendPrintQrCE> FrzDashboardMaturation_WeightByTypeSelection(FrzLotProductionSelectionPalletSendFilter obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzDashboardMaturation_WeightByTypeSelection(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }
        #endregion
    }
}
