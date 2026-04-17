using SunExpert.SupplyChain.Repository;
using SunExpert.SupplyChain.RepositoryInterface.UoW;
using SunExpert.SupplyChain.ServiceInterface;

namespace SunExpert.SupplyChain.Service
{
    public partial class SupplyChainService : ISupplyChainService
    {
        private ISupplyChainUoW GetUoWInstance()
        {
            return new SupplyChainUoW();
        }
    }
}
