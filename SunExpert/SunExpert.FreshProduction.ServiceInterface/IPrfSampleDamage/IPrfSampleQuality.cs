using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain;
using Sunexpert.FreshProduction.Domain.Customize;

namespace SunExpert.FreshProduction.ServiceInterface
{
    public partial interface IFreshProductionService
    {
        List<PrfBrixDetailCE> PrfBrixDetail_ALL_L(int RcfID, int NtpIDForeman);
        void PrfSampleQuality_save(PrfSampleQuality obj);
        void PrfSampleQuality_saveFooter(PrfSampleQuality obj);
        PrfSampleLotCE PrfSampleQuality_S(int RcfID, int NtpIDForeman, int isSample);

        void PrfReceptionFreshTypeAlert_U(int RcfID);

        PrfSampleQuality PrfSampleQuality_Saveswitchv(PrfSampleQuality sq);

        PrfSampleQuality PrfSampleQuality_findSampleByRcfID(PrfSampleQuality sq);
        PrfSampleQualityBrixCE PrfSampleQuality_saveObsBrix(PrfSampleQualityBrixCE sq);

        #region Guardar los detalles de PrfSampleQualityDamage
        PrfSampleQualityDamage PrfSampleQualityDamage_Save(PrfSampleQualityDamage obj);
        #endregion
    }
}
