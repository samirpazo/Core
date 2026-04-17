using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;

namespace SunExpert.FrozenProduction.RepositoryInterface.Repository
{
    public partial interface IFrozenProductionRepository
    {
        /*FrzChamberIncomePalletCE FrzCameraIncomePallet_Search(int PapID);*/
        List<FrzChamberIncomePalletCE> getTunnelChamber(FrzChamberIncomePalletCE obj);
        List<FrzChamberIncomePalletCE> getPalletBygroupID(FrzChamberIncomePalletCE obj);
        FrzChamberIncomePalletCE getDataPallet(FrzChamberIncomePalletCE obj);


        /*DataTableAdapter FrzAssingBingToLine_P(DataTableRequest dr);*/
    }
}
