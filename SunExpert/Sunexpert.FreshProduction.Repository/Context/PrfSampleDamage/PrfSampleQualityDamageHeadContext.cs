using System.Collections.Generic;
using System.Linq;
using Sunexpert.FreshProduction.Domain;
using Sunexpert.FreshProduction.Domain.Customize;
using SunExpert.Framework.Sql;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionContext
    {

        public List<PrfSampleQualityDamageHeadCE> PrfSampleQualityDamageHead_L(PrfSampleQualityDamageHeadCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "PrfSampleQualityDamageHead_L",
                    SqlHelper.SqlParameter("RcfID", obj.RcfID)
                    , SqlHelper.SqlParameter("RcfGngID", obj.RcfGngID)
                );

            return ObjContext.Translate<PrfSampleQualityDamageHeadCE>(reader).ToList();
        }


        #region Actualizar en grupo las cabeceras con con la general
        public void PrfSampleQualityDamageHead_UpdateGroup(PrfSampleQuality obj)
        {
            SqlHelper.ExecuteSqlCommand(
                    this,
                    "PrfSampleQualityDamageHead_UpdateGroup",
                    SqlHelper.SqlParameter("RcfID", obj.RcfID),
                    SqlHelper.SqlParameter("SquID", obj.SquID)
                );
        }
        #endregion


        #region Buscar los detalles (PrfSampleQualityDamage) por su cabecera (PrfSampleQualityDamageHead)
        public List<PrfSampleQualityDamageCE> PrfSampleQualityDamage_SearchByHead(int SqhID)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "PrfSampleQualityDamage_SearchByHead",
                    SqlHelper.SqlParameter("SqhID", SqhID)
                );

            return ObjContext.Translate<PrfSampleQualityDamageCE>(reader).ToList();
        }
        #endregion

    }
}
