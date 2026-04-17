//using SunExpert.Security.Domain;
using System.Collections.Generic;
using SunExpert.TechnicalAssistance.Domain.Customize;

namespace SunExpert.TechnicalAssistance.ServiceInterface
{
    public partial interface ITechnicalAssistanceService
    {
        List<TasArticleTypeVisitaCE> TasArticleTypeVisitavt_List(int PlId, string Search);

    }
}
