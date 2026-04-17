using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.General.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.RepositoryInterface.Repository
{
    public partial interface IFrozenProductionRepository
    {
        List<FrzChamberPrePackingCE> FrzChamberPrePacking_List(FrzChamberPrePackingCE obj);
        DataTableAdapter FrzChamberPrePacking_RPTEX(DataTableRequest dr);
        List<FrzChamberPrePackingDetailCE> FrzChamberPrePackingDetail_List(FrzChamberPrePackingDetailCE obj);

        List<FrzChamberPrePackingDetailCE> ResumenDetail_List(FrzChamberPrePackingCE obj);

        FrzChamberIncomePalletCE FrzChamberPrePackingDetail_Agrupar(FrzChamberIncomePalletCE obj);
        List<GenCampaignAreaCE> FrzChamberPrePacking_GetCampaigns(FrzChamberIncomePalletCE obj);

        List<FrzChamberPrePackingCE> FrzChamberPrePacking_ListPicking(FrzChamberPrePackingCE obj);
        List<FrzChamberPrePackingCE> FrzChamberPrePacking_ListPickingDispatch(FrzChamberPrePackingCE obj);
        FrzChamberIncomePalletDetailCE FrzChamberPrePackingDetail_AgruparDetail(FrzChamberIncomePalletDetailCE item);

    }
}
