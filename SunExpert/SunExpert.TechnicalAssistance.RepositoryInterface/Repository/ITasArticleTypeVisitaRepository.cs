using System.Collections.Generic;
using SunExpert.Framework.DataRepositoryInterface;
using SunExpert.TechnicalAssistance.Domain.Customize;

namespace SunExpert.TechnicalAssistance.RepositoryInterface
{
    public partial interface ITechnicalAssistanceRepository : IRepositoryDev
    {
        List<TasArticleTypeVisitaCE> TasArticleTypeVisitavt_List(int DedID, string Search);

    }
}
