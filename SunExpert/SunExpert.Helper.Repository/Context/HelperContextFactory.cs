namespace SunExpert.Helper.Repository
{
    public static class HelperContextFactory
    {
        public static HelperContext GetContext()
        {
            return new HelperContext();
        }
        public static HelperContext GetContext(string nameOrConnectionString)
        {
            return new HelperContext(nameOrConnectionString);
        }
    }
}
