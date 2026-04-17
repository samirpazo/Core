using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain.Customize;

namespace Sunexpert.FreshProduction.RepositoryInterface.Repository
{
    public partial interface IFreshProductionRepository
    {

        List<PrfTagPresentationSupervisorCE> PrfTagPresentationSupervisor_Print(byte TypeArea);

        List<PrfTagLotproductionCE> PrfTagLotproduction_List(PrfTagLotproductionCE obj);
    }
}
