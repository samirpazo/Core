using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.RepositoryInterface.Repository
{
    public partial interface IFrozenProductionRepository
    {
        DataTableAdapter FrzIncomePalletRepacking_P(DataTableRequest dr);

        int FrzIncomePalletRepacking_I(FrzIncomePalletRepackingCE obj);

        int FrzIncomePalletRepacking_U(FrzIncomePalletRepackingCE obj);

        int FrzPackingAssingBingToTable_Repackaging(FrzIncomePalletRepackingCE obj);

        int FrzAssemblyBigBox_Repacking_U(FrzAssemblyBigBoxRepackingCE obj);

        int FrzIncomePalletRepacking_SaveDetail(FrzChamberIncomePalletDetailCE details);
    }
}
