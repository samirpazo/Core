using SunExpert.Framework.DataContextInterface;

namespace SunExpert.Logger
{
    public static class LogRepositoryFactory
    {
        public static ILogRepository LogRepository(IContextDbContext db)
        {
            return new LogRepository(db);
        }
    }

}
