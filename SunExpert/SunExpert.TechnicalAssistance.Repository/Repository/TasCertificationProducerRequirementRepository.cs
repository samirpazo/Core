using System.Collections.Generic;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain.Customize;

namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceRepository
    {
        #region TasCertificationProducerRequirement
        public DataTableAdapter TasCertificationProducerRequirement_P(DataTableRequest dt)
        {
            return _DbContext.TasCertificationProducerRequirement_P(dt);
        }

        public List<TasCertificationProducerRequirementCE> TasCertificationProducerRequirement_List(int CpID)
        {
            return _DbContext.TasCertificationProducerRequirement_List(CpID);
        }
        #endregion
    }
}
