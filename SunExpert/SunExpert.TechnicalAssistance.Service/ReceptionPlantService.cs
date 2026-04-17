using System;
using System.Collections.Generic;
using SunExpert.TechnicalAssistance.Domain.Customize;
using SunExpert.TechnicalAssistance.RepositoryInterface;

namespace SunExpert.TechnicalAssistance.Service
{
    //internal class ReceptionPlantService
    public partial class TechnicalAssistanceService
    {
        public List<TasReceptionFreshCE> PrfReceptionPlant_L(TasReceptionFreshCE dr)
        {
            var list = new List<TasReceptionFreshCE>();
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.TechnicalAssistanceRepository.PrfReceptionPlant_L(dr);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }

        public List<LgsReferralGuideCE> TasReceptionPlantList_Data(string RegSerie, string RegNumber)
        {
            var list = new List<LgsReferralGuideCE>();
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.TechnicalAssistanceRepository.TasReceptionPlantList_Data(RegSerie, RegNumber);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }
    }
}
