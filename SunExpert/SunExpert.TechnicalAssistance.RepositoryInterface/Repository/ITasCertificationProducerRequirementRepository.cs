using System.Collections.Generic;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain.Customize;

namespace SunExpert.TechnicalAssistance.RepositoryInterface
{
    public partial interface ITechnicalAssistanceRepository
    {
        DataTableAdapter TasCertificationProducerRequirement_P(DataTableRequest dt);


        List<TasCertificationProducerRequirementCE> TasCertificationProducerRequirement_List(int CpID);


    }

}
