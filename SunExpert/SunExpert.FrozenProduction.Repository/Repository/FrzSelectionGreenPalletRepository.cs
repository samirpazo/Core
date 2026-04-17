using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {
        public DataTableAdapter FrzSelectionGreenPallet_P(DataTableRequest obj)
        {
            return _DbContext.FrzSelectionGreenPallet_P(obj);
        }
        public List<FrzSelectionGreenPalletCE> FrzSelectionGreenPallet_List(FrzSelectionGreenPalletCE obj)
        {
            return _DbContext.FrzSelectionGreenPallet_List(obj);
        }
        public FrzSelectionGreenPalletCE FrzSelectionGreenPallet_SendPallet(FrzSelectionGreenPallet obj)
        {
            return _DbContext.FrzSelectionGreenPallet_SendPallet(obj);
        }
        public List<FrzLotProductionSelectionPalletSendDetailPrintQRCE> GetDetailQR(int LlpID)
        {
            return _DbContext.GetDetailQR(LlpID);
        }

        public FrzSelectionGreenPalletSendCE updateQuantitysJaba(FrzSelectionGreenPalletSendCE obj)
        {
            return _DbContext.updateQuantitysJaba(obj);
        }
    }
}
