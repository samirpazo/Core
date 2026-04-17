using SunExpert.Framework.DataContextInterface;
using SunExpert.General.RepositoryInterface;

namespace SunExpert.General.Repository
{
    public static class GeneralRepositoryFactory
    {
        public static IGeneralRepository GeneralRepository(IContextDbContext db)
        {
            return new GeneralRepository(db);
        }
    }
}
