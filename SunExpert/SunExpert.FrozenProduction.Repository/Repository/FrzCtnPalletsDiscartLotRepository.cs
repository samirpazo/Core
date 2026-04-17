using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {
        public DataTableAdapter FrzCtnPalletsDiscartLotDetail_P(DataTableRequest dt)
        {
            return _DbContext.FrzCtnPalletsDiscartLotDetail_P(dt);
        }
        public List<FrzProcessSamplingCE> FrzCtnProcessSamplingJabas_S(FrzProcessSamplingCE obj)
        {
            return _DbContext.FrzCtnProcessSamplingJabas_S(obj);
        }


        public int FrzCtnPalletsDiscartLot_I(FrzCtnPalletsDiscartLotCE obj)
        {
            return _DbContext.FrzCtnPalletsDiscartLot_I(obj);
        }

        public List<FrzCtnPalletsDiscartLotCE> FrzCtnPalletsDiscartLot_L(FrzCtnPalletsDiscartLotCE obj)
        {
            return _DbContext.FrzCtnPalletsDiscartLot_L(obj);
        }

        public int FrzCtnPalletsDiscartLot_DLT(FrzCtnPalletsDiscartLotCE obj)
        {
            return _DbContext.FrzCtnPalletsDiscartLot_DLT(obj);
        }

        public int FrzCtnPalletsDiscartLotDetail_I_VP(FrzCtnPalletsDiscartLotDetailCE obj)
        {
            return _DbContext.FrzCtnPalletsDiscartLotDetail_I_VP(obj);
        }

        public int FrzCtnPalletsDiscartLotDetail_I_CORK(FrzCtnPalletsDiscartLotDetailCE obj)
        {
            return _DbContext.FrzCtnPalletsDiscartLotDetail_I_CORK(obj);
        }

        public List<FrzCtnPalletsDiscartLotCE> FrzCtnDetailsPaelletsDiscart(FrzCtnPalletsDiscartLotCE obj)
        {
            return _DbContext.FrzCtnDetailsPaelletsDiscart(obj);
        }

        public List<FrzCtnPalletsDiscartLotCE> FrzSavePalletMaturation_Count(FrzCtnPalletsDiscartLotCE obj)
        {
            return _DbContext.FrzSavePalletMaturation_Count(obj);
        }

        public int FrzCtnPalletsDiscartLot_U(FrzCtnPalletsDiscartLotDetailCE obj)
        {
            return _DbContext.FrzCtnPalletsDiscartLot_U(obj);
        }

        public int FrzCtnPalletsDiscartLotDetail_U(FrzCtnPalletsDiscartLotDetailCE obj)
        {
            return _DbContext.FrzCtnPalletsDiscartLotDetail_U(obj);
        }

        /* public int FrzCtnPalletsDiscartLotDetailPrintQR_S(FrzCtnPalletsDiscartLotDetailCE obj)
        {
            return _DbContext.FrzCtnPalletsDiscartLotDetailPrintQR_S(obj);
        }*/

        public List<FrzCtnPalletsDiscartLotDetailCE> FrzCtnPalletsDiscartLotDetailPrintQR_S(FrzCtnPalletsDiscartLotDetailCE obj)
        {
            return _DbContext.FrzCtnPalletsDiscartLotDetailPrintQR_S(obj);
        }

        public List<FrzCtnPalletsDiscartLotDetailCE> FrzCtnPalletsDiscartLotDetailSend_S(FrzCtnPalletsDiscartLotDetailCE obj)
        {
            return _DbContext.FrzCtnPalletsDiscartLotDetailSend_S(obj);
        }


        public FrzLotProductionSelectionPalletSend FrzLotProductionSelectionPallet_Send_Conditioned(FrzLotProductionSelectionPalletSend obj)
        {
            return _DbContext.FrzLotProductionSelectionPallet_Send_Conditioned(obj);
        }



    }
}
