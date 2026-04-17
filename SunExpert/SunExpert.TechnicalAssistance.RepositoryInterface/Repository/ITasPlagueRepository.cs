using System.Collections.Generic;
using SunExpert.Framework.DataRepositoryInterface;
using SunExpert.TechnicalAssistance.Domain;

namespace SunExpert.TechnicalAssistance.RepositoryInterface
{
    public partial interface ITechnicalAssistanceRepository : IRepositoryDev
    {
        List<TasPlagueCE> TasPlagueList(TasPlagueCE dt);
    }

}
