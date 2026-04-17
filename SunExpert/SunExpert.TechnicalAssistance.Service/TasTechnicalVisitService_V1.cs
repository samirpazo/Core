using System;
using System.Collections.Generic;
using SunExpert.TechnicalAssistance.Domain;
using SunExpert.TechnicalAssistance.RepositoryInterface;

namespace SunExpert.TechnicalAssistance.Service
{
    public partial class TechnicalAssistanceService
    {
        public List<TasTechnicalVisitCE> TasTechnicalVisitByNtpIDByDate(TasTechnicalVisitCE dr)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.TechnicalAssistanceRepository.TasTechnicalVisitByNtpIDByDate(dr);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }
    }
}
