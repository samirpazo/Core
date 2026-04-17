using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain;
using Sunexpert.FreshProduction.Domain.Customize;

namespace Sunexpert.FreshProduction.RepositoryInterface.Repository
{
    public partial interface IFreshProductionRepository
    {
        List<PrfSampleQualityDamageHeadCE> PrfSampleQualityDamageHead_L(PrfSampleQualityDamageHeadCE obj);

        #region Actualizar en grupo las cabeceras con con la general
        void PrfSampleQualityDamageHead_UpdateGroup(PrfSampleQuality obj);
        #endregion

        #region Buscar los detalles (PrfSampleQualityDamage) por su cabecera (PrfSampleQualityDamageHead)
        List<PrfSampleQualityDamageCE> PrfSampleQualityDamage_SearchByHead(int SqhID);
        #endregion
    }
}
