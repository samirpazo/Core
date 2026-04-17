using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FreshProduction.ServiceInterface
{
    public partial interface IFreshProductionService
    {

        PrfTurnPresentation PrfTurnPresentation_S(PrfTurnPresentation obj);

        List<PrfTurnPresentationCE> PrfTurnPresentation_L(int TrnID);

        DataTableAdapter PrfTurnPresentation_P(DataTableRequest dt);

    }
}
