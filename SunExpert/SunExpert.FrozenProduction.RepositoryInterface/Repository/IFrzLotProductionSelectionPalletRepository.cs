using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;

namespace SunExpert.FrozenProduction.RepositoryInterface.Repository
{
    public partial interface IFrozenProductionRepository
    {
        //List<FrzLotProductionSelectionPalletCE> FrzLotProductionSelectionPalletDed_S(int PrsID);
        List<FrzLotProductionSelectionPalletCE> FrzLotProductionSelectionPalletDed_S(FrzLotProductionSelectionPalletFilterCE obj);


        List<FrzLotProductionSelectionPalletCE> FrzLotProductionSelectionPallet_S(FrzLotProductionSelectionPalletCE obj);
    }
}
