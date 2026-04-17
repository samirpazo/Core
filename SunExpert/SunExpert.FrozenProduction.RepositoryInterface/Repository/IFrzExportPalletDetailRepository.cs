using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.RepositoryInterface.Repository
{
    public partial interface IFrozenProductionRepository
    {

        DataTableAdapter FrzExportPalletDetail_P(DataTableRequest dt);
        List<FrzExportPalletDetailCE> FrzExportPalletDetail_List(int ExpID);

    }
}
