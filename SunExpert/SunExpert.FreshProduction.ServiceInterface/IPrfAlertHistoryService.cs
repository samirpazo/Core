using System;
using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain.Entity;
using SunExpert.TechnicalAssistance.Domain.Customize;

namespace SunExpert.FreshProduction.ServiceInterface
{
    public partial interface IFreshProductionService
    {

        #region FreshProduction
        PrfAlertHistory PrfAlertHistory_S(PrfAlertHistory obj);

        List<TasListSuppliesCE> TasAlertHistory_SuppliesNotRecommended(int FltID, DateTime date);
        #endregion

    }
}
