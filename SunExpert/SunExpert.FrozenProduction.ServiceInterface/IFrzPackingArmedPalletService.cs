using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.General.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {
        DataTableAdapter FrzPackingArmedPallet_P(DataTableRequest dt);

        FrzPackingArmedPallet FrzPackingArmedPallet_Save(FrzPackingArmedPallet obj);


        List<FrzPackingArmedPalletCE> FrzPackingArmedPallet_List(FrzPackingArmedPalletCE obj);

        List<FrzPackingArmedPalletCE> FrzPackingArmedPallet_GetQr(FrzPackingArmedPalletCE obj);

        List<FrzPackingArmedPalletCE> FrzPackingArmedPalletDetail_LD(FrzPackingArmedPalletCE obj);

        List<FrzPackingArmedPalletCE> FrzPackingArmedPallet_Send_GetQr(FrzPackingArmedPalletCE obj);

        int FrzPackingArmedPallet_G(FrzPackingArmedPalletCE obj);
        //FrzPackingArmedPalletCE FrzPackingArmedPallet_G(FrzPackingArmedPalletCE obj);
        List<FrzPackingArmedPalletCE> FrzPackingArmedPallet_CodeGroupPallet(FrzPackingArmedPalletCE obj);

        List<GenCampaignAreaCE> FrzPackingArmedPallet_getCampaignArea(FrzPackingArmedPalletCE obj);




    }
}
