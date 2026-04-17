using System.Collections.Generic;
using SunExpert.TechnicalAssistance.Domain.Customize;

namespace SunExpert.TechnicalAssistance.ServiceInterface
{
    public partial interface ITechnicalAssistanceService
    {
        #region TasCertificationRequirement
        List<TasCertificationRequirementCE> TasCertificationRequirement_List(int CsID);
        #endregion
    }
}
