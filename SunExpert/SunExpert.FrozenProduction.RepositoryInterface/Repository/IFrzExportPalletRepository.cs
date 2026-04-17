using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.RepositoryInterface.Repository
{
    public partial interface IFrozenProductionRepository
    {

        DataTableAdapter FrzExportPallet_P(DataTableRequest dt);

        List<FrzProcessPalletCE> FrzProcessPallet_L();

        List<FrzExportPalletCE> FrzExportPalletKG_L(FrzExportPalletFilter obj);

        List<FrzExportPalletAvailableKGCE> FrzExportPalletAvailableKG_L(FrzExportPalletFilter obj);

    }
}
