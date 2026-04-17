using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain;
using Sunexpert.FreshProduction.Domain.Customize;

namespace Sunexpert.FreshProduction.RepositoryInterface.Repository
{
    public partial interface IFreshProductionRepository
    {
        List<PrfBrixDetailCE> PrfBrixDetail_ALL_L(int RcfID, int NtpIDForeman);
        PrfSampleLotCE PrfSampleQuality_S(int RcfID, int NtpIDForeman, int isSample);
        void PrfReceptionFreshTypeAlert_U(int RcfID);

        PrfSampleQuality PrfSampleQuality_Saveswitchv(PrfSampleQuality sq);

        PrfSampleQuality PrfSampleQuality_findSampleByRcfID(PrfSampleQuality sq);

        void PrfSampleQuality_saveFooter(PrfSampleQuality obj);

        PrfSampleQualityBrixCE PrfSampleQuality_saveObsBrix(PrfSampleQualityBrixCE samplequality);
    }
}
