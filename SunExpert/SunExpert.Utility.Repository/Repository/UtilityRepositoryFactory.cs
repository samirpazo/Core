using SunExpert.Framework.DataContextInterface;
using SunExpert.Utility.RepositoryInterface.Repository;

namespace SunExpert.Utility.Repository
{
    public static class UtilityRepositoryFactory
    {
        public static IUtilityRepository UtilityRepository(IContextDbContext db)
        {
            return new UtilityRepository(db);
        }
    }
}
