using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;

namespace SunExpert.FrozenProduction.RepositoryInterface.Repository
{
    //internal interface IFrzDollProccessRepository
    public partial interface IFrozenProductionRepository
    {
        List<FrzLotProductionSelectionPalletCE> FrzDollProccess_palletGoing(FrzDollProccessFilterPalletCE filter);
        List<FrzDollProccessCE> FrzDollProccess_L(FrzDollProccessFilterPalletCE obj);
        List<FrzDollProccessCE> FrzDollProccess_Storage_L(FrzDollProccessCE fil);


        List<FrzDollProccessCE> FrzCtnDollTable_Filter(FrzDollProccessCE fil);
        FrzDollProccessCE savePosition(FrzDollProccessCE obj);
        FrzDollProccessCE getDlpCodBase(FrzDollProccessCE fil);
        FrzDollProccessCE FrzDollProccess_saveDiscard(FrzDollProccessCE obj);
    }
}