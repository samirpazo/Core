
using SunExpert.FrozenProduction.Repository;
using SunExpert.FrozenProduction.RepositoryInterface.Repository;
using SunExpert.FrozenProduction.RepositoryInterface.UoW;
using SunExpert.FrozenProduction.ServiceInterface;
namespace SunExpert.FrozenProduction.Service
{
    public partial class FrozenProductionService : IFrozenProductionService
    {
        private IFrozenProductionUoW GetUoWInstance()
        {
            return new FrozenProductionUow();
            //return _securityUoW;
        }
    }
}
