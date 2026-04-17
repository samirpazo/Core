using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {

        #region Obtener datos de Parihuela para muestreo
        FrzMaturationTunnelPalletCE FrzMaturationTunnelPallet_Search(int LlpID);
        #endregion






        List<FrzLotProductionSelectionPalletCE> FrzLotProductionSelectionPalletDed_S(FrzLotProductionSelectionPalletFilterCE obj);

        FrzLotProductionSelectionPallet FrzLotProductionSelectionPallet_Save(FrzLotProductionSelectionPallet obj);


        List<FrzLotProductionSelectionPalletCE> FrzLotProductionSelectionPallet_S(FrzLotProductionSelectionPalletCE obj);


    }
}
