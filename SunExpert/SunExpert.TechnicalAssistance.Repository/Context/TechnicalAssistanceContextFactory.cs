
namespace SunExpert.TechnicalAssistance.Repository
{
    public static class TechnicalAssistanceContextFactory
    {
        public static TechnicalAssistanceContext GetContext()
        {
            return new TechnicalAssistanceContext();
        }
        public static TechnicalAssistanceContext GetContext(string nameOrConnectionString)
        {
            return new TechnicalAssistanceContext(nameOrConnectionString);
        }
    }
}
