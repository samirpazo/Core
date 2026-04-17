using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {
        public DataTableAdapter FrzIncomePalletRepacking_P(DataTableRequest dr)
        {
            return _DbContext.FrzIncomePalletRepacking_P(dr);
        }

        public int FrzIncomePalletRepacking_I(FrzIncomePalletRepackingCE obj)
        {
            return _DbContext.FrzIncomePalletRepacking_I(obj);
        }
        public int FrzIncomePalletRepacking_U(FrzIncomePalletRepackingCE obj)
        {
            return _DbContext.FrzIncomePalletRepacking_U(obj);
        }
        public int FrzPackingAssingBingToTable_Repackaging(FrzIncomePalletRepackingCE obj)
        {
            return _DbContext.FrzPackingAssingBingToTable_Repackaging(obj);
        }
        public int FrzAssemblyBigBox_Repacking_U(FrzAssemblyBigBoxRepackingCE obj)
        {
            return _DbContext.FrzAssemblyBigBox_Repacking_U(obj);
        }
        public int FrzIncomePalletRepacking_SaveDetail(FrzChamberIncomePalletDetailCE obj)
        {
            return _DbContext.FrzIncomePalletRepacking_SaveDetail(obj);
        }
    }
}
