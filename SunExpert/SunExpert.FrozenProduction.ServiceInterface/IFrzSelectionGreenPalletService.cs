using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {
        DataTableAdapter FrzSelectionGreenPallet_P(DataTableRequest dr);
        FrzSelectionGreenPallet FrzSelectionGreenPallet_Save(FrzSelectionGreenPallet obj);
        List<FrzSelectionGreenPalletCE> FrzSelectionGreenPallet_List(FrzSelectionGreenPalletCE obj);
        FrzSelectionGreenPalletCE FrzSelectionGreenPallet_SendPallet(FrzSelectionGreenPallet obj);
        List<FrzLotProductionSelectionPalletSendDetailPrintQRCE> GetDetailQR(int LlpID);
        List<FrzSelectionGreenPalletSendCE> updateQuantitysJaba(List<FrzSelectionGreenPalletSendCE> objs);
    }
}
