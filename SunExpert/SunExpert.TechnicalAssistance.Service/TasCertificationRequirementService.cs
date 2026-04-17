using System.Collections.Generic;
using SunExpert.TechnicalAssistance.Domain.Customize;
using SunExpert.TechnicalAssistance.RepositoryInterface;

namespace SunExpert.TechnicalAssistance.Service
{
    public partial class TechnicalAssistanceService
    {

        public List<TasCertificationRequirementCE> TasCertificationRequirement_List(int CsID)
        {
            List<TasCertificationRequirementCE> list = new List<TasCertificationRequirementCE>();

            using (ITechnicalAssistanceUoW ouw = GetUoWInstance())
            {
                list = ouw.TechnicalAssistanceRepository.TasCertificationRequirement_List(CsID);
            }
            return list;
        }


    }
}
