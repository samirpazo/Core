using SunExpert.Framework.DataContextInterface;
using SunExpert.Logistics.RepositoryInterface.Repository;

namespace SunExpert.Logistics.Repository.Repository
{

    public static class LogisticsRepositoryFactory
    {
        public static ILogisticsRepository HumanResourceRepository(IContextDbContext db)
        {
            return new LogisticsRepository(db);
        }
    }
}
