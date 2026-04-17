namespace SunExpert.Utility.Repository
{
    public static class UtilityContextFactory
    {
        public static UtilityContext GetContext()
        {
            return new UtilityContext();
        }
        public static UtilityContext GetContext(string nameOrConnectionString)
        {
            return new UtilityContext(nameOrConnectionString);
        }
    }
}
