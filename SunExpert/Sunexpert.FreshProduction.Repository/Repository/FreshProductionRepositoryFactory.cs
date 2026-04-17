using Sunexpert.FreshProduction.RepositoryInterface.Repository;
using SunExpert.Framework.DataContextInterface;

namespace Sunexpert.FreshProduction.Repository
{
    public static class FreshProductionRepositoryFactory
    {
        public static IFreshProductionRepository FreshProductionRepository(IContextDbContext db)
        {
            return new FreshProductionRepository(db);
        }
    }
}
