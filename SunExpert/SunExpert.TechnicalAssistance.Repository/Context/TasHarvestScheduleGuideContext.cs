using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.TechnicalAssistance.Domain.Customize.TasReferralGuide;

namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceContext
    {
        #region Obtener los datos para guia de remisión de fruta
        public TasFruitReferralGuideCE TasHarvestSchedule_fruitReferralGuide(int HvsID)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                    , "TasHarvestSchedule_fruitReferralGuide"
                    , SqlHelper.SqlParameter("HvsID", HvsID)
                );

            TasFruitReferralGuideCE dta = ObjContext.Translate<TasFruitReferralGuideCE>(reader).FirstOrDefault();

            return dta;
        }
        #endregion

        #region Obtener los datos para guia de remisión de material
        public TasMaterialReferralGuideCE TasHarvestSchedule_materialReferralGuide(string HvsID)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                    , "TasHarvestSchedule_materialReferralGuide"
                    , SqlHelper.SqlParameter("HvsID", HvsID)
                );

            TasMaterialReferralGuideCE dta = ObjContext.Translate<TasMaterialReferralGuideCE>(reader).FirstOrDefault();
            reader.NextResult();

            if (dta != null)
            {
                dta.details = ObjContext.Translate<TasMaterialReferralGuideDetailCE>(reader).ToList();
            }

            return dta;
        }
        #endregion
    }
}
