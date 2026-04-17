using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Entity;

namespace SunExpert.FreshProduction.ServiceInterface
{
    public partial interface IFreshProductionService
    {
        PrfSampleQualityDamageHead PrfSampleQualityDamageHead_Save(PrfSampleQualityDamageHead obj);

        List<PrfSampleQualityDamageHeadCE> PrfSampleQualityDamageHead_L(PrfSampleQualityDamageHeadCE obj);

        #region Actualizar en grupo las cabeceras con con la general
        void PrfSampleQualityDamageHead_UpdateGroup(PrfSampleQuality obj);
        #endregion

        #region Buscar los detalles (PrfSampleQualityDamage) por su cabecera (PrfSampleQualityDamageHead)
        List<PrfSampleQualityDamageCE> PrfSampleQualityDamage_SearchByHead(int SqhID);
        #endregion

    }
}
