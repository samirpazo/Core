using SunExpert.Framework.DataContextInterface;
using SunExpert.Management.RepositoryInterface;

namespace SunExpert.Management.Repository
{
    public static class ManagementRepositoryFactory
    {
        public static IManagementRepository ManagementRepository(IContextDbContext db)
        {
            return new ManagementRepository(db);
        }
        public static IContextDbContext ManagementContext(string nameOrConnectionString)
        {
            IContextDbContext db = ManagementContextFactory.GetContext(nameOrConnectionString);
            return db;
        }
    }
}
