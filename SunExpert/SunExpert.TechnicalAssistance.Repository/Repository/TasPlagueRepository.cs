using System.Collections.Generic;
using SunExpert.TechnicalAssistance.Domain;

namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceRepository
    {
        public List<TasPlagueCE> TasPlagueList(TasPlagueCE dt)
        {
            return _DbContext.TasPlagueList(dt);
        }
    }
}
