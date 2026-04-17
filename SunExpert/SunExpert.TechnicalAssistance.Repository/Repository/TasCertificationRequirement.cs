using System.Collections.Generic;
using SunExpert.TechnicalAssistance.Domain.Customize;

namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceRepository
    {
        #region TasCertificationRequirement
        public List<TasCertificationRequirementCE> TasCertificationRequirement_List(int CsID)
        {
            return _DbContext.TasCertificationRequirement_List(CsID);
        }
        #endregion
    }
}
