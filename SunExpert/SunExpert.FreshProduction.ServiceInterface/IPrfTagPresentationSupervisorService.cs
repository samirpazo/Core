using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Entity;

namespace SunExpert.FreshProduction.ServiceInterface
{
    public partial interface IFreshProductionService
    {

        PrfTagPresentationSupervisor PrfTagPresentationSupervisor_S(PrfTagPresentationSupervisor obj);
        List<PrfTagPresentationSupervisorCE> PrfTagPresentationSupervisor_Print(byte TypeArea);
        List<PrfTagLotproductionCE> PrfTagLotproduction_List(PrfTagLotproductionCE obj);

    }
}
