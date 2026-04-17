using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.RepositoryInterface.Repository
{
    public partial interface IFrozenProductionRepository
    {
        DataTableAdapter FrzCtnPalletsDiscartLotDetail_P(DataTableRequest dt);

        List<FrzProcessSamplingCE> FrzCtnProcessSamplingJabas_S(FrzProcessSamplingCE obj);

        int FrzCtnPalletsDiscartLot_I(FrzCtnPalletsDiscartLotCE obj);

        List<FrzCtnPalletsDiscartLotCE> FrzCtnPalletsDiscartLot_L(FrzCtnPalletsDiscartLotCE obj);

        int FrzCtnPalletsDiscartLot_DLT(FrzCtnPalletsDiscartLotCE obj);

        int FrzCtnPalletsDiscartLotDetail_I_VP(FrzCtnPalletsDiscartLotDetailCE obj);

        int FrzCtnPalletsDiscartLotDetail_I_CORK(FrzCtnPalletsDiscartLotDetailCE obj);

        List<FrzCtnPalletsDiscartLotCE> FrzCtnDetailsPaelletsDiscart(FrzCtnPalletsDiscartLotCE obj);

        List<FrzCtnPalletsDiscartLotCE> FrzSavePalletMaturation_Count(FrzCtnPalletsDiscartLotCE obj);

        int FrzCtnPalletsDiscartLot_U(FrzCtnPalletsDiscartLotDetailCE obj);

        int FrzCtnPalletsDiscartLotDetail_U(FrzCtnPalletsDiscartLotDetailCE obj);

        /*int FrzCtnPalletsDiscartLotDetailPrintQR_S(FrzCtnPalletsDiscartLotDetailCE obj);*/

        List<FrzCtnPalletsDiscartLotDetailCE> FrzCtnPalletsDiscartLotDetailPrintQR_S(FrzCtnPalletsDiscartLotDetailCE obj);

        List<FrzCtnPalletsDiscartLotDetailCE> FrzCtnPalletsDiscartLotDetailSend_S(FrzCtnPalletsDiscartLotDetailCE obj);


        FrzLotProductionSelectionPalletSend FrzLotProductionSelectionPallet_Send_Conditioned(FrzLotProductionSelectionPalletSend obj);

    }
}
