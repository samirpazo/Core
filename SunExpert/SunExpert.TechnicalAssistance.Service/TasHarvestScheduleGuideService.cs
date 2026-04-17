using System;
using SunExpert.Logger;
using SunExpert.TechnicalAssistance.Domain.Customize.TasReferralGuide;
using SunExpert.TechnicalAssistance.RepositoryInterface;

namespace SunExpert.TechnicalAssistance.Service
{
    public partial class TechnicalAssistanceService
    {
        #region Obtener los datos para guia de remisión de fruta
        public TasFruitReferralGuideCE TasHarvestSchedule_fruitReferralGuide(int HvsID)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.TechnicalAssistanceRepository.TasHarvestSchedule_fruitReferralGuide(HvsID);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion

        #region Obtener los datos para guia de remisión de material
        public TasMaterialReferralGuideCE TasHarvestSchedule_materialReferralGuide(string HvsID)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.TechnicalAssistanceRepository.TasHarvestSchedule_materialReferralGuide(HvsID);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion
    }
}
