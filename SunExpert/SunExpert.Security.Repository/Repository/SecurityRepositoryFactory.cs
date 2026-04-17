using SunExpert.Framework.DataContextInterface;
using SunExpert.Security.RepositoryInterface;

namespace SunExpert.Security.Repository
{
    public static class SecurityRepositoryFactory
    {
        public static ISecurityRepository SecurityRepository(IContextDbContext db)
        {
            return new SecurityRepository(db);
        }
    }
}
