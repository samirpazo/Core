using SunExpert.Framework.DataRepository;
using SunExpert.TechnicalAssistance.Domain.Customize.TasReferralGuide;
using SunExpert.TechnicalAssistance.RepositoryInterface;

namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceRepository : RepositoryDev, ITechnicalAssistanceRepository
    {
        #region Obtener los datos para guia de remisión de fruta
        public TasFruitReferralGuideCE TasHarvestSchedule_fruitReferralGuide(int HvsID)
        {
            return _DbContext.TasHarvestSchedule_fruitReferralGuide(HvsID);
        }
        #endregion

        #region Obtener los datos para guia de remisión de material
        public TasMaterialReferralGuideCE TasHarvestSchedule_materialReferralGuide(string HvsID)
        {
            return _DbContext.TasHarvestSchedule_materialReferralGuide(HvsID);
        }
        #endregion
    }
}
