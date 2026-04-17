using System;
using System.Collections.Generic;
using SunExpert.TechnicalAssistance.Domain.Customize;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionRepository
    {

        #region TasCertificationSchedule
        public List<TasListSuppliesCE> TasAlertHistory_SuppliesNotRecommended(int FltID, DateTime date)
        {
            return _DbContext.TasAlertHistory_SuppliesNotRecommended(FltID, date);
        }
        #endregion

    }
}
