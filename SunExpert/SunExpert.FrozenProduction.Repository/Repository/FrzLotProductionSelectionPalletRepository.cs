using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {
        public List<FrzLotProductionSelectionPalletCE> FrzLotProductionSelectionPalletDed_S(FrzLotProductionSelectionPalletFilterCE obj)
        {
            return _DbContext.FrzLotProductionSelectionPalletDed_S(obj);
        }


        public List<FrzLotProductionSelectionPalletCE> FrzLotProductionSelectionPallet_S(FrzLotProductionSelectionPalletCE obj)
        {
            return _DbContext.FrzLotProductionSelectionPallet_S(obj);
        }
    }
}
