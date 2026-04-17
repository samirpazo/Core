using SunExpert.Framework.DataContextInterface;
using SunExpert.TechnicalAssistance.RepositoryInterface;

namespace SunExpert.TechnicalAssistance.Repository
{
    public static class TechnicalAssistanceRepositoryFactory
    {
        public static ITechnicalAssistanceRepository TechnicalAssistanceRepository(IContextDbContext db)
        {
            return new TechnicalAssistanceRepository(db);
        }
    }
}
