using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Entity;

namespace Sunexpert.FreshProduction.RepositoryInterface.Repository
{
    public partial interface IFreshProductionRepository
    {
        List<PrfBrixCE> PrfBrixColorVariety_L(int VrtID);

        #region Brix - Cargar Guia de Cosecha
        List<PrfWeighedByBatchGuideCE> PrBrixGuide_L(PrfWeighedByBatchFilter obj);
        #endregion

        PrfBrix PrfBrixGetByForeman_L(int rcfID, int ntpIDForeman);
    }
}
