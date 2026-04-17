using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain;
using Sunexpert.FreshProduction.Domain.Customize;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionRepository
    {
        public List<PrfBrixDetailCE> PrfBrixDetail_ALL_L(int RcfID, int NtpIDForeman)
        {
            return _DbContext.PrfBrixDetail_ALL_L(RcfID, NtpIDForeman);
        }
        public PrfSampleLotCE PrfSampleQuality_S(int RcfID, int NtpIDForeman, int isSample)
        {
            return _DbContext.PrfSampleQuality_S(RcfID, NtpIDForeman, isSample);
        }

        public void PrfReceptionFreshTypeAlert_U(int RcfID)
        {
            _DbContext.PrfReceptionFreshTypeAlert_U(RcfID);
        }

        public void PrfSampleQuality_saveFooter(PrfSampleQuality obj)
        {
            _DbContext.PrfSampleQuality_saveFooter(obj);
        }

        public PrfSampleQuality PrfSampleQuality_Saveswitchv(PrfSampleQuality sq)
        {
            return _DbContext.PrfSampleQuality_Saveswitchv(sq);
        }

        public PrfSampleQuality PrfSampleQuality_findSampleByRcfID(PrfSampleQuality sq)
        {
            return _DbContext.PrfSampleQuality_findSampleByRcfID(sq);
        }

        public PrfSampleQualityBrixCE PrfSampleQuality_saveObsBrix(PrfSampleQualityBrixCE sq)
        {
            return _DbContext.PrfSampleQuality_saveObsBrix(sq);
        }
    }
}
