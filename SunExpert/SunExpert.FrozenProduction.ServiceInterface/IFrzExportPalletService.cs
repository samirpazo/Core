using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {

        DataTableAdapter FrzExportPallet_P(DataTableRequest dr);

        FrzExportPallet FrzExportPallet_Save(FrzExportPallet obj);

        List<FrzProcessPalletCE> FrzProcessPallet_L();

        List<FrzExportPalletCE> FrzExportPalletKG_L(FrzExportPalletFilter obj);
        List<FrzExportPalletAvailableKGCE> FrzExportPalletAvailableKG_L(FrzExportPalletFilter obj);

    }
}
