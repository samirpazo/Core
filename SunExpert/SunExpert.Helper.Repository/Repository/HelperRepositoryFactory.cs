using SunExpert.Framework.DataContextInterface;

namespace SunExpert.Helper.Repository
{
    public static class HelperRepositoryFactory
    {
        public static HelperRepository HelperRepository(IContextDbContext db)
        {
            return new HelperRepository(db);
        }
    }
}
