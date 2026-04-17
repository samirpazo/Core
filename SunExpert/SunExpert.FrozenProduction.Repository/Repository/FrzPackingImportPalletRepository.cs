using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {
        public DataTableAdapter FrzPackingImportPallet_P(DataTableRequest dt)
        {
            return _DbContext.FrzPackingImportPallet_P(dt);
        }

        public List<FrzPackingImportPalletCE> FrzPackingImportPallet_L(FrzPackingImportPalletCE dt)
        {
            return _DbContext.FrzPackingImportPallet_L(dt);
        }

        public List<FrzPackingImportPalletHeaderCE> FrzPackingImportPalletHeader_L(FrzPackingImportPalletHeaderCE dt)
        {
            return _DbContext.FrzPackingImportPalletHeader_L(dt);
        }
    }
}
