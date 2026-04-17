using System.Collections.Generic;
using SunExpert.TechnicalAssistance.Domain.Customize;

namespace SunExpert.TechnicalAssistance.RepositoryInterface
{
    public partial interface ITechnicalAssistanceRepository
    {
        List<TasCertificationRequirementCE> TasCertificationRequirement_List(int CsID);
    }
}
