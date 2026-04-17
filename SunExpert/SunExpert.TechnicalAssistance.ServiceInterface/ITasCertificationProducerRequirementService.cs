using System.Collections.Generic;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain.Customize;
using SunExpert.TechnicalAssistance.Domain.Entity;

namespace SunExpert.TechnicalAssistance.ServiceInterface
{
    public partial interface ITechnicalAssistanceService
    {
        #region TasCertificationProducerRequirement
        TasCertificationProducerRequirement TasCertificationProducerRequirement_Save(TasCertificationProducerRequirement obj);

        DataTableAdapter TasCertificationProducerRequirement_P(DataTableRequest dt);

        List<TasCertificationProducerRequirementCE> TasCertificationProducerRequirement_List(int CpID);
        #endregion
    }
}
