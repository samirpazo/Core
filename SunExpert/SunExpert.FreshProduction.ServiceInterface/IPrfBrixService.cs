using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Entity;

namespace SunExpert.FreshProduction.ServiceInterface
{
    public partial interface IFreshProductionService
    {
        List<PrfBrixCE> PrfBrixColorVariety_L(int VrtID);
        PrfBrix PrfBrix_save(PrfBrix obj);

        #region Brix - Cargar Guia de Cosecha
        List<PrfWeighedByBatchGuideCE> PrBrixGuide_L(PrfWeighedByBatchFilter obj);
        #endregion

        PrfBrix PrfBrixGetByForeman_L(int rcfID, int ntpIDForeman);
    }
}
