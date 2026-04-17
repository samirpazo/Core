using SunExpert.Framework.DataRepositoryInterface;
using SunExpert.TechnicalAssistance.Domain.Customize.TasReferralGuide;

namespace SunExpert.TechnicalAssistance.RepositoryInterface
{
    public partial interface ITechnicalAssistanceRepository : IRepositoryDev
    {
        #region Obtener los datos para guia de remisión de fruta
        TasFruitReferralGuideCE TasHarvestSchedule_fruitReferralGuide(int HvsID);
        #endregion

        #region Obtener los datos para guia de remisión de material
        TasMaterialReferralGuideCE TasHarvestSchedule_materialReferralGuide(string HvsID);
        #endregion
    }
}
