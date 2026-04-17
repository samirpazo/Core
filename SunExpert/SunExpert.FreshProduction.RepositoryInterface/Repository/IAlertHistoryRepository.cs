using System;
using System.Collections.Generic;
using SunExpert.TechnicalAssistance.Domain.Customize;

namespace Sunexpert.FreshProduction.RepositoryInterface.Repository
{
    public partial interface IFreshProductionRepository
    {

        List<TasListSuppliesCE> TasAlertHistory_SuppliesNotRecommended(int FltID, DateTime date);

    }
}
