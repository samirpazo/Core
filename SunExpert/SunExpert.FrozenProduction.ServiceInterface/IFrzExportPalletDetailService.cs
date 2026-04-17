using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {

        DataTableAdapter FrzExportPalletDetail_P(DataTableRequest dt);
        List<FrzExportPalletDetailCE> FrzExportPalletDetail_List(int ExpID);

    }
}
