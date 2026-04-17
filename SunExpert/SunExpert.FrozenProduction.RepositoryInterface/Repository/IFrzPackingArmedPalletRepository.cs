using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.General.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.RepositoryInterface.Repository
{
    public partial interface IFrozenProductionRepository
    {
        DataTableAdapter FrzPackingArmedPallet_P(DataTableRequest dt);


        List<FrzPackingArmedPalletCE> FrzPackingArmedPallet_List(FrzPackingArmedPalletCE dt);

        List<FrzPackingArmedPalletCE> FrzPackingArmedPallet_GetQr(FrzPackingArmedPalletCE obj);

        List<FrzPackingArmedPalletCE> FrzPackingArmedPalletDetail_LD(FrzPackingArmedPalletCE obj);

        List<FrzPackingArmedPalletCE> FrzPackingArmedPallet_Send_GetQr(FrzPackingArmedPalletCE obj);

        int FrzPackingArmedPallet_G(int PapID, int CumID, int NumberBoxes, int TypePacking, decimal WeightNetBoxes, int UsrUpdateID, int UsrCreateID, int TypeCultive, int VrtID, string PalletGroupIDDetail);
        //FrzPackingArmedPalletCE FrzPackingArmedPallet_G(FrzPackingArmedPalletCE obj);

        List<FrzPackingArmedPalletCE> FrzPackingArmedPallet_CodeGroupPallet(FrzPackingArmedPalletCE obj);
        List<GenCampaignAreaCE> FrzPackingArmedPallet_getCampaignArea(FrzPackingArmedPalletCE obj);

        FrzPackingArmedBoxDetailCE frzUpdateArmedBoxDetail(int PxdID, int TotalBox, int delete);

    }
}
