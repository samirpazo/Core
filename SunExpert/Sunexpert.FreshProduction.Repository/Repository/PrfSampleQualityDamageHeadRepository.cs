using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain;
using Sunexpert.FreshProduction.Domain.Customize;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionRepository
    {
        public List<PrfSampleQualityDamageHeadCE> PrfSampleQualityDamageHead_L(PrfSampleQualityDamageHeadCE obj)
        {
            return _DbContext.PrfSampleQualityDamageHead_L(obj);
        }


        #region Actualizar en grupo las cabeceras con con la general
        public void PrfSampleQualityDamageHead_UpdateGroup(PrfSampleQuality obj)
        {
            _DbContext.PrfSampleQualityDamageHead_UpdateGroup(obj);
        }
        #endregion

        #region Buscar los detalles (PrfSampleQualityDamage) por su cabecera (PrfSampleQualityDamageHead)
        public List<PrfSampleQualityDamageCE> PrfSampleQualityDamage_SearchByHead(int SqhID)
        {
            return _DbContext.PrfSampleQualityDamage_SearchByHead(SqhID);
        }
        #endregion
    }
}
