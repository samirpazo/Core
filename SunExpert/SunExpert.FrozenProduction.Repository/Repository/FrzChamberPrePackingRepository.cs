using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.General.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {
        public List<FrzChamberPrePackingCE> FrzChamberPrePacking_List(FrzChamberPrePackingCE obj)
        {
            return _DbContext.FrzChamberPrePacking_List(obj);
        }
        public DataTableAdapter FrzChamberPrePacking_RPTEX(DataTableRequest dr)
        {
            return _DbContext.FrzChamberPrePacking_RPTEX(dr);
        }

        public List<FrzChamberPrePackingDetailCE> FrzChamberPrePackingDetail_List(FrzChamberPrePackingDetailCE obj)
        {
            return _DbContext.FrzChamberPrePackingDetail_List(obj);
        }

        public List<FrzChamberPrePackingDetailCE> ResumenDetail_List(FrzChamberPrePackingCE obj)
        {
            return _DbContext.ResumenDetail_List(obj);
        }

        public FrzChamberIncomePalletCE FrzChamberPrePackingDetail_Agrupar(FrzChamberIncomePalletCE obj)
        {
            return _DbContext.FrzChamberPrePackingDetail_Agrupar(obj);
        }

        public FrzChamberIncomePalletDetailCE FrzChamberPrePackingDetail_AgruparDetail(FrzChamberIncomePalletDetailCE obj)
        {
            return _DbContext.FrzChamberPrePackingDetail_AgruparDetail(obj);
        }

        public List<GenCampaignAreaCE> FrzChamberPrePacking_GetCampaigns(FrzChamberIncomePalletCE obj)
        {
            return _DbContext.FrzChamberPrePacking_GetCampaigns(obj);
        }

        public List<FrzChamberPrePackingCE> FrzChamberPrePacking_ListPicking(FrzChamberPrePackingCE obj)
        {
            return _DbContext.FrzChamberPrePacking_ListPicking(obj);
        }
        public List<FrzChamberPrePackingCE> FrzChamberPrePacking_ListPickingDispatch(FrzChamberPrePackingCE obj)
        {
            return _DbContext.FrzChamberPrePacking_ListPickingDispatch(obj);
        }



    }
}
