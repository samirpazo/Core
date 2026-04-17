using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    //internal class IFrozenProductionService
    public partial interface IFrozenProductionService
    {
        FrzDollProccess FrzDollProccess_Save(FrzDollProccess obj);
        List<FrzDollProccessCE> FrzDollProccess_L(FrzDollProccessFilterPalletCE obj);
        List<FrzDollProccessCE> FrzDollProccess_Storage_L(FrzDollProccessCE fil);
        List<FrzLotProductionSelectionPalletCE> FrzDollProccess_palletGoing(FrzDollProccessFilterPalletCE filter);

        List<FrzDollProccessCE> FrzCtnDollTable_Filter(FrzDollProccessCE fil);
        FrzDollProccessCE savePosition(FrzDollProccessCE obj);
        FrzDollProccessCE getDlpCodBase(FrzDollProccessCE obj);
        FrzDollProccessCE FrzDollProccess_saveDiscard(FrzDollProccessCE obj);
    }
}