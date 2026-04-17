using SunExpert.Framework.DataContextInterface;
using SunExpert.SafetyHealthAtWork.RepositoryInterface;

namespace SunExpert.SafetyHealthAtWork.Repository
{
    public class SafetyHealtAtWorkRepositoryFactory
    {

        public static ISafetyHealthAtWorkRepository SafetyHealtAtWorkRepository(IContextDbContext db)
        {
            return new SafetyHealthAtWorkRepository(db);
        }
        public static IContextDbContext ManagementContext(string nameOrConnectionString)
        {
            IContextDbContext db = SafetyHealthAtWorkContextFactory.GetContext(nameOrConnectionString);
            return db;
        }
    }
}
