using System.Collections.Generic;
using SunExpert.TechnicalAssistance.Domain.Customize;

namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceRepository
    {
        public List<TasArticleTypeVisitaCE> TasArticleTypeVisitavt_List(int DedID, string Search)
        {
            return _DbContext.TasArticleTypeVisitavt_List(DedID, Search);
        }
    }
}