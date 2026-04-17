using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {
        public DataTableAdapter FrzExportPallet_P(DataTableRequest dt)
        {
            return _DbContext.FrzExportPallet_P(dt);
        }

        public List<FrzProcessPalletCE> FrzProcessPallet_L()
        {
            return _DbContext.FrzProcessPallet_L();
        }

        public List<FrzExportPalletCE> FrzExportPalletKG_L(FrzExportPalletFilter obj)
        {
            return _DbContext.FrzExportPalletKG_L(obj);
        }

        public List<FrzExportPalletAvailableKGCE> FrzExportPalletAvailableKG_L(FrzExportPalletFilter obj)
        {
            return _DbContext.FrzExportPalletAvailableKG_L(obj);
        }


    }
}
