using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {


        public DataTableAdapter FrzExportPalletDetail_P(DataTableRequest dt)
        {
            return _DbContext.FrzExportPalletDetail_P(dt);
        }

        public List<FrzExportPalletDetailCE> FrzExportPalletDetail_List(int ExpID)
        {
            return _DbContext.FrzExportPalletDetail_List(ExpID);
        }

    }
}
