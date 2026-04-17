using SunExpert.Framework.DataContextInterface;
using SunExpert.SupplyChain.RepositoryInterface.Repository;

namespace SunExpert.SupplyChain.Repository
{
    public static class SupplyChainRepositoryFactory
    {
        public static ISupplyChainRepository SupplyChainRepository(IContextDbContext db)
        {
            return new SupplyChainRepository(db);
        }
    }
}
