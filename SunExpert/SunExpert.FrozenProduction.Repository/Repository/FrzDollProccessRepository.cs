using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;

namespace SunExpert.FrozenProduction.Repository
{
    //internal class FrzDollProccessRepository
    public partial class FrozenProductionRepository
    {
        public List<FrzLotProductionSelectionPalletCE> FrzDollProccess_palletGoing(FrzDollProccessFilterPalletCE filter)
        {
            return _DbContext.FrzDollProccess_palletGoing(filter);
        }

        public List<FrzDollProccessCE> FrzDollProccess_L(FrzDollProccessFilterPalletCE obj)
        {
            return _DbContext.FrzDollProccess_L(obj);
        }

        public List<FrzDollProccessCE> FrzDollProccess_Storage_L(FrzDollProccessCE fil)
        {
            return _DbContext.FrzDollProccess_Storage_L(fil);
        }


        public List<FrzDollProccessCE> FrzCtnDollTable_Filter(FrzDollProccessCE fil)
        {
            return _DbContext.FrzCtnDollTable_Filter(fil);
        }


        public FrzDollProccessCE savePosition(FrzDollProccessCE obj)
        {
            return _DbContext.savePosition(obj);
        }
        public FrzDollProccessCE getDlpCodBase(FrzDollProccessCE obj)
        {
            return _DbContext.getDlpCodBase(obj);
        }
        public FrzDollProccessCE FrzDollProccess_saveDiscard(FrzDollProccessCE obj)
        {
            return _DbContext.FrzDollProccess_saveDiscard(obj);
        }
    }
}