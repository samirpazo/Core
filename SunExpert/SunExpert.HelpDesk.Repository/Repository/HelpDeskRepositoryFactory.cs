using SunExpert.Framework.DataContextInterface;
using SunExpert.HelpDesk.Domain.IRepository;

namespace SunExpert.HelpDesk.Repository
{
    public static class HelpDeskRepositoryFactory
    {
        public static IHelpDeskRepository HelpDeskRepository(IContextDbContext db)
        {
            return new HelpDeskRepository(db);
        }
    }
}
