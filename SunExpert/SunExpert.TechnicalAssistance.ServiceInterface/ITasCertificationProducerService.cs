using System.Collections.Generic;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain.Entity;

namespace SunExpert.TechnicalAssistance.ServiceInterface
{
    public partial interface ITechnicalAssistanceService
    {
        #region TasCertificationSchedule
        void TasCertificationProducer_Save(List<TasCertificationProducer> obj);

        DataTableAdapter TasCertificationProducer_P(DataTableRequest dt);
        #endregion
    }
}
