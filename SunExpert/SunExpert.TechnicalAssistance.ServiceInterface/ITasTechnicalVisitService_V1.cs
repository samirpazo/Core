using System.Collections.Generic;
using SunExpert.TechnicalAssistance.Domain;

namespace SunExpert.TechnicalAssistance.ServiceInterface
{
    public partial interface ITechnicalAssistanceService
    {
        List<TasTechnicalVisitCE> TasTechnicalVisitByNtpIDByDate(TasTechnicalVisitCE obj);
    }
}
