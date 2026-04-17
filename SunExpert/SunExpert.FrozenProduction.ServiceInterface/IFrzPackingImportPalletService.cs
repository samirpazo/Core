using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.Helper.Plugin;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {
        DataTableAdapter FrzPackingImportPallet_P(DataTableRequest dr);
        FrzPackingImportPallet FrzPackingImportPallet_S(FrzPackingImportPallet obj);
        List<FrzPackingImportPalletCE> FrzPackingImportPallet_L(FrzPackingImportPalletCE dt);
        List<FrzPackingImportPalletHeaderCE> FrzPackingImportPalletHeader_L(FrzPackingImportPalletHeaderCE dt);
    }
}

