using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.FrozenProduction.RepositoryInterface.Repository
{
    public partial interface IFrozenProductionRepository
    {
        DataTableAdapter FrzPackingImportPallet_P(DataTableRequest dt);
        List<FrzPackingImportPalletCE> FrzPackingImportPallet_L(FrzPackingImportPalletCE dt);
        List<FrzPackingImportPalletHeaderCE> FrzPackingImportPalletHeader_L(FrzPackingImportPalletHeaderCE dt);
    }
}
