using SunExpert.Framework.DataContextInterface;
using SunExpert.FrozenProduction.RepositoryInterface.Repository;

namespace SunExpert.FrozenProduction.Repository
{
    public static class FrozenProductionRepositoryFactory
    {
        public static IFrozenProductionRepository FrozenProductionRepository(IContextDbContext db)
        {
            return new FrozenProductionRepository(db);
        }
    }
}
