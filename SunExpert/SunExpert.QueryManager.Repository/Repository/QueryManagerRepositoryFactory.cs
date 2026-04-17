using SunExpert.Framework.DataContextInterface;
using SunExpert.QueryManager.RepositoryInterface.Repository;

namespace SunExpert.QueryManager.Repository
{
    public static class QueryManagerRepositoryFactory
    {
        public static IQueryManagerRepository QueryManagerRepository(IContextDbContext db)
        {
            return new QueryManagerRepository(db);
        }
    }
}
