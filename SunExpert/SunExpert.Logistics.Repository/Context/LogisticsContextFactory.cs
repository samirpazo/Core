namespace SunExpert.Logistics.Repository.Context
{

    public static class LogisticsContextFactory
    {
        public static LogisticsContext GetContext()
        {
            return new LogisticsContext();
        }
        public static LogisticsContext GetContext(string nameOrConnectionString)
        {
            return new LogisticsContext(nameOrConnectionString);
        }
    }
}
