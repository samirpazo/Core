namespace SunExpert.Logger
{

    public static class LogContextFactory
    {
        public static LogContext GetContext()
        {
            return new LogContext();
        }
        public static LogContext GetContext(string nameOrConnectionString)
        {
            return new LogContext(nameOrConnectionString);
        }
    }

}
