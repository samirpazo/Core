using SunExpert.Framework.DataContextInterface;

using SunExpert.HumanResource.Repository;
using SunExpert.HumanResource.RepositoryInterface.Repository;

namespace SunExpert.General.Repository
{
    public static class HumanResourceRepositoryFactory
    {
        public static IHumanResourceRepository HumanResourceRepository(IContextDbContext db)
        {
            return new HumanResourceRepository(db);
        }
    }
}
