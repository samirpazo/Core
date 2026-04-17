using System.Collections.Generic;
using SunExpert.TechnicalAssistance.Domain.Customize;
using SunExpert.TechnicalAssistance.RepositoryInterface;

namespace SunExpert.TechnicalAssistance.Service
{
    public partial class TechnicalAssistanceService
    {
        public List<TasGenUbigeeCE> GenUbigee_List(string Search)
        {
            List<TasGenUbigeeCE> dta = new List<TasGenUbigeeCE>();
            using (ITechnicalAssistanceUoW ouw = GetUoWInstance())
            {
                dta = ouw.TechnicalAssistanceRepository.GenUbigee_List(Search);
            }
            return dta;
        }


    }
}
