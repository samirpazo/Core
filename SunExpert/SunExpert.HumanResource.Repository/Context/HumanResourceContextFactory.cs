namespace SunExpert.HumanResource.Repository
{
    public static class HumanResourceContextFactory
    {
        public static HumanResourceContext GetContext()
        {
            return new HumanResourceContext();
        }
        public static HumanResourceContext GetContext(string nameOrConnectionString)
        {
            return new HumanResourceContext(nameOrConnectionString);
        }
    }
}
