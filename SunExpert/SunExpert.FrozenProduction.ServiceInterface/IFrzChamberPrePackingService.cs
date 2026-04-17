using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.General.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {
        FrzChamberPrePacking FrzChamberPrePacking_Save(FrzChamberPrePacking fas);
        List<FrzChamberPrePackingCE> FrzChamberPrePacking_List(FrzChamberPrePackingCE fas);
        DataTableAdapter FrzChamberPrePacking_RPTEX(DataTableRequest dr);
        List<FrzChamberPrePackingDetailCE> FrzChamberPrePackingDetail_List(FrzChamberPrePackingDetailCE fas);
        List<FrzChamberPrePackingDetailCE> ResumenDetail_List(FrzChamberPrePackingCE fas);
        FrzChamberIncomePalletCE FrzChamberPrePackingDetail_Agrupar(FrzChamberIncomePalletCE fas);
        List<GenCampaignAreaCE> FrzChamberPrePacking_GetCampaigns(FrzChamberIncomePalletCE obj);
        List<FrzChamberPrePackingCE> FrzChamberPrePacking_ListPicking(FrzChamberPrePackingCE fas);
        List<FrzChamberPrePackingCE> FrzChamberPrePacking_ListPickingDispatch(FrzChamberPrePackingCE fas);
    }
}
