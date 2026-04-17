using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain.Customize;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionRepository
    {

        public List<PrfTagPresentationSupervisorCE> PrfTagPresentationSupervisor_Print(byte TypeArea)
        {
            return _DbContext.PrfTagPresentationSupervisor_Print(TypeArea);
        }

        public List<PrfTagLotproductionCE> PrfTagLotproduction_List(PrfTagLotproductionCE obj)
        {
            return _DbContext.PrfTagLotproduction_List(obj);
        }

    }
}
