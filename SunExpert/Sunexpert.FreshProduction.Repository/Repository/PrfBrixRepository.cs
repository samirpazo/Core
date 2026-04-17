using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Entity;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionRepository
    {
        public List<PrfBrixCE> PrfBrixColorVariety_L(int VrtID)
        {
            return _DbContext.PrfBrixColorVariety_L(VrtID);
        }


        #region Brix - Cargar Guia de Cosecha
        public List<PrfWeighedByBatchGuideCE> PrBrixGuide_L(PrfWeighedByBatchFilter obj)
        {
            return _DbContext.PrBrixGuide_L(obj);
        }
        #endregion

        public PrfBrix PrfBrixGetByForeman_L(int rcfID, int ntpIDForeman)
        {
            return _DbContext.PrfBrixGetByForeman_L(rcfID, ntpIDForeman);
        }
    }
}
