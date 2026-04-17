using SunExpert.Crm.RepositoryInterface.Repository;
using SunExpert.Framework.DataContextInterface;

namespace SunExpert.Crm.Repository
{
    public static class CrmRepositoryFactory
    {
        public static ICrmRepository CrmRepository(IContextDbContext db)
        {
            return new CrmRepository(db);
        }
    }
}
