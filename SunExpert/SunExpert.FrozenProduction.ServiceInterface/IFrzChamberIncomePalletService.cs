using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {
        //FrzCameraIncomePalletCE FrzCameraIncomePallet_Search(int PapID);

        List<FrzChamberIncomePalletCE> getTunnelChamber(FrzChamberIncomePalletCE obj);
        FrzChamberIncomePallet FrzChamberIncomePallet_save(FrzChamberIncomePallet obj);
        List<FrzChamberIncomePalletCE> getPalletBygroupID(FrzChamberIncomePalletCE obj);
        FrzChamberIncomePalletCE getDataPallet(FrzChamberIncomePalletCE obj);
        List<FrzChamberIncomePallet> FrzChamberIncomePallet_saveOld(List<FrzChamberIncomePallet> obj);
        //DataTableAdapter FrzAssingBingToLine_P(DataTableRequest dr);
    }
}
