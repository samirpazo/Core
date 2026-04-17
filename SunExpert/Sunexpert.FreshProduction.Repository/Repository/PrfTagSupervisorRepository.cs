using Sunexpert.FreshProduction.Domain.Customize;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionRepository
    {

        public PrfTagSupervisorCE PrfTagSupervisorCE_Supervisor()
        {
            return _DbContext.PrfTagSupervisorCE_Supervisor();
        }

    }
}
