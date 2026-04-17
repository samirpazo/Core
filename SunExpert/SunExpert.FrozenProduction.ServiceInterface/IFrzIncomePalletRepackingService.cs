using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {
        DataTableAdapter FrzIncomePalletRepacking_P(DataTableRequest dr);

        int FrzIncomePalletRepacking_I(FrzIncomePalletRepackingCE obj);

        int FrzIncomePalletRepacking_U(FrzIncomePalletRepackingCE obj);

        int FrzPackingAssingBingToTable_Repackaging(FrzIncomePalletRepackingCE obj);

        int FrzAssemblyBigBox_Repacking_U(FrzAssemblyBigBoxRepackingCE obj);

        int FrzIncomePalletRepacking_SaveDetail(List<FrzChamberIncomePalletDetailCE> details);

    }
}
