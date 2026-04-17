using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.General.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {
        public DataTableAdapter FrzPackingArmedPallet_P(DataTableRequest dt)
        {
            return _DbContext.FrzPackingArmedPallet_P(dt);
        }


        public List<FrzPackingArmedPalletCE> FrzPackingArmedPallet_List(FrzPackingArmedPalletCE dt)
        {
            return _DbContext.FrzPackingArmedPallet_List(dt);
        }

        public List<FrzPackingArmedPalletCE> FrzPackingArmedPallet_GetQr(FrzPackingArmedPalletCE obj)
        {
            return _DbContext.FrzPackingArmedPallet_GetQr(obj);
        }

        public List<FrzPackingArmedPalletCE> FrzPackingArmedPalletDetail_LD(FrzPackingArmedPalletCE obj)
        {
            return _DbContext.FrzPackingArmedPalletDetail_LD(obj);
        }

        public List<FrzPackingArmedPalletCE> FrzPackingArmedPallet_Send_GetQr(FrzPackingArmedPalletCE obj)
        {
            return _DbContext.FrzPackingArmedPallet_Send_GetQr(obj);

        }
        public int FrzPackingArmedPallet_G(int PapID, int CumID, int NumberBoxes, int TypePacking, decimal WeightNetBoxes, int UsrUpdateID, int UsrCreateID, int TypeCultive, int VrtID, string PalletGroupIDDetail)
        //public FrzPackingArmedPalletCE FrzPackingArmedPallet_G(FrzPackingArmedPalletCE obj)
        {
            return _DbContext.FrzPackingArmedPallet_G(PapID, CumID, NumberBoxes, TypePacking, WeightNetBoxes, UsrUpdateID, UsrCreateID, TypeCultive, VrtID, PalletGroupIDDetail);
        }
        public List<FrzPackingArmedPalletCE> FrzPackingArmedPallet_CodeGroupPallet(FrzPackingArmedPalletCE obj)
        {
            return _DbContext.FrzPackingArmedPallet_CodeGroupPallet(obj);

        }

        public List<GenCampaignAreaCE> FrzPackingArmedPallet_getCampaignArea(FrzPackingArmedPalletCE obj)
        {
            return _DbContext.FrzPackingArmedPallet_getCampaignArea(obj);

        }

        public FrzPackingArmedBoxDetailCE frzUpdateArmedBoxDetail(int PxdID, int TotalBox, int delete)
        {
            return _DbContext.frzUpdateArmedBoxDetail(PxdID, TotalBox, delete);
        }
        //FrzPackingArmedPallet_getCampaignArea
    }
}
