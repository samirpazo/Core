using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.RepositoryInterface.Repository
{
    public partial interface IFrozenProductionRepository
    {
        DataTableAdapter FrzSelectionGreenPallet_P(DataTableRequest obj);
        List<FrzSelectionGreenPalletCE> FrzSelectionGreenPallet_List(FrzSelectionGreenPalletCE obj);
        FrzSelectionGreenPalletCE FrzSelectionGreenPallet_SendPallet(FrzSelectionGreenPallet obj);
        List<FrzLotProductionSelectionPalletSendDetailPrintQRCE> GetDetailQR(int LlpID);
        FrzSelectionGreenPalletSendCE updateQuantitysJaba(FrzSelectionGreenPalletSendCE obj);
    }
}
